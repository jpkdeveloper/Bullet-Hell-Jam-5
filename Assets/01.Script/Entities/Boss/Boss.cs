using Abilities;
using BehaviorTree;
using Modifications;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;

namespace Entities
{
    public class Boss : Entity<BossSO>, IBTMachine
    {
        public BossSO BossSO => (BossSO)EntitySO;

        [field: Header("Boss Abilities")]
        [field: SerializeField] public List<AbilityPrimarySO> DefaultAbilitiesSOList { get; private set; }
        private Dictionary<AbilityPrimarySO, AbilityPrimary> bossAbilityMap = new();

        [Header("Scene Debug")]
        public BossSO BossSOTest;

        // AI
        public Dictionary<string, object> dataBT { get => _dataBT; }
        protected Dictionary<string, object> _dataBT = new();
        protected BTNode root;
        protected NavMeshAgent nmAgent;
        protected Transform target;

        public override int CurrentHealth
        {
            set
            {
                if (!IsActive) return;

                _currentHealth = value;

                if (_currentHealth >= _maxHealth)
                {
                    _currentHealth = _maxHealth;
                    healthText.text = _currentHealth.ToString();
                    //healthBar.ToggleHealthBar(false);
                }

                else if (_currentHealth <= 0)
                {
                    //EnemyManager.Instance.ReturnEnemyToPool(this);
                    DestroyEntity();
                }

                else
                {
                    healthText.text = _currentHealth.ToString();
                    //healthBar.ToggleHealthBar(true);
                }

                //healthBar.SetHealthBarValue(_currentHealth, _maxHealth);
            }

            get
            {
                return _currentHealth;
            }
        }

        protected override void SetMaxHealth(int maxHealth)
        {

            if (!IsActive) return;

            _maxHealth = maxHealth;

            if (_maxHealth < 1)
            {
                _maxHealth = 1;
            }

            if (_currentHealth >= _maxHealth)
            {
                _currentHealth = _maxHealth;
                healthText.text = _currentHealth.ToString();
                //healthBar.ToggleHealthBar(false);
            }

            else
            {
                healthText.text = _currentHealth.ToString();
                //healthBar.ToggleHealthBar(true);
            }

            //healthBar.SetHealthBarValue(_currentHealth, _maxHealth);

        }

        protected override void Start()
        {
            ConstraintSource source = new ConstraintSource
            {
                sourceTransform = EnemyManager.Instance.transform,
                weight = 1,
            };

            healthBarRotConstraint.weight = 1;
            healthBarRotConstraint.AddSource(source);
            healthBarRotConstraint.constraintActive = true;

            if (BossSOTest != null)
            {
                AssignBoss(BossSOTest);
            }

            foreach (AbilityPrimarySO abilityPrimarySO in DefaultAbilitiesSOList)
            {
                InsertEnemyAbility(abilityPrimarySO);
            }

            root = SetUpBT();
        }

        private void Update()
        {
            if (!IsActive) return;

            UpdateBT();
        }

        public void AssignBoss(BossSO enemySO)
        {
            AssignEntity(enemySO);
        }

        public override void UpdateEntityStats()
        {
            SetMaxHealth(EntityModifications.Instance.GetHealthModified(EntitySO));
            SetMovementSpeed(EntityModifications.Instance.GetMovementModified(EntitySO));

            WeaponPrimary.Ability.UpdateAbilityStats();

            foreach(AbilityPrimary abilityPrimary in bossAbilityMap.Values)
            {
                abilityPrimary.UpdateAbilityStats();
            }
        }

        public void InsertEnemyAbility(AbilityPrimarySO abilityPrimarySO)
        {

            foreach (var currentAbility in bossAbilityMap)
            {
                if (abilityPrimarySO == currentAbility.Key)
                {
                    return;
                }
            }

            AbilityPrimary ability = new(abilityPrimarySO, this);
            bossAbilityMap.Add(abilityPrimarySO, ability);
        }

        protected override void DestroyEntity()
        {
            base.DestroyEntity();

            BossManager.Instance.DeactivateBoss();
        }

        public override bool Shoot(Vector3 pos)
        {
            throw new System.NotImplementedException();
        }

        //Since bosses have a bunch more abilities, they need a specific shoot method for it
        public bool TryCastBossAbility(AbilityPrimarySO abilitySO, Vector3 pos, out Coroutine bossAbilityRoutine)
        {
            bossAbilityRoutine = null;

            if (bossAbilityMap.ContainsKey(abilitySO))
            {
                bossAbilityMap[abilitySO].TryCast(pos, out Coroutine abilityCoroutine);

                bossAbilityRoutine = abilityCoroutine;
                return true;
            }

            return false;
        }

        // AI
        protected void UpdateBT()
        {
            if (root != null)
            {
                root.Eveluate();
            }
        }

        protected BTNode SetUpBT()
        {
            nmAgent = GetComponent<NavMeshAgent>();
            target = GameObject.FindWithTag("Player").transform;

            BTNode _root = new BTSelector(new List<BTNode> {
                new UseBossNodeAbilitySequence(),
                new BTSequence(new List<BTNode> {
                    new MoveToNewNode(nmAgent),
                    new RotateTowards(transform, target, 10000f),
                }),
            });

            _root.RegisterMachine(this);

            return _root;
        }
        //
    }
    #region BT Node for Boss
    public static class ListExt
    {
        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = list.Count - 1; i > 1; i--)
            {
                int rnd = Random.Range(0, i + 1);
                T value = list[rnd];
                list[rnd] = list[i];
                list[i] = value;
            }
        }
    }

    public class MoveToNewNode : BTNode
    {
        private NavMeshAgent nmAgent;
        private int nmAreaMask;
        private bool moving;
        private Vector3 currentNodeNavPos;

        private int numNodes;
        private List<int> shuffledNodeIndices;
        private int currentShuffledNodeIdx;

        public MoveToNewNode(NavMeshAgent nmAgent)
        {
            this.nmAgent = nmAgent;

            nmAreaMask = NavMesh.GetAreaFromName("Everything");
            moving = false;
            numNodes = BossManager.Instance.NodeLocations.Length;
            shuffledNodeIndices = new(numNodes);
            for (int i=0; i<numNodes; ++i)
            {
                shuffledNodeIndices.Add(i);
            }
            shuffledNodeIndices.Shuffle();
            currentShuffledNodeIdx = -1;
        }

        public override NodeState Eveluate()
        {
            if (nmAgent == null)
            {
                Debug.LogError("NavMeshAgent was null!");
                return NodeState.FAILURE;
            }

            Vector3 curPos = nmAgent.transform.position;

            if (moving)
            {
                if (Vector3.Distance(curPos, currentNodeNavPos) > 0.05)
                {
                    return NodeState.RUNNING;
                }
                else
                {
                    // Reached new position, clear data
                    //Debug.LogFormat("Reached new position");
                    SetData("CurrentBossNode", BossManager.Instance.NodeLocations[shuffledNodeIndices[currentShuffledNodeIdx]]);
                    moving = false;
                    return NodeState.SUCCESS;
                }
            }

            currentShuffledNodeIdx++;
            if (currentShuffledNodeIdx == numNodes)
            {
                // Reached the end of the node list, shuffle it again and restart
                int lastNodeIdx = shuffledNodeIndices.Last();
                shuffledNodeIndices.Shuffle();
                if (shuffledNodeIndices.First() == lastNodeIdx)
                {
                    // If the first node after shuffling is the one we just used
                    // swap it with the last one in the list
                    int tmp = shuffledNodeIndices.First();
                    shuffledNodeIndices[0] = shuffledNodeIndices.Last();
                    shuffledNodeIndices[numNodes-1] = tmp;
                }
                currentShuffledNodeIdx = 0;
            }
            BossNode currentNode = BossManager.Instance.NodeLocations[shuffledNodeIndices[currentShuffledNodeIdx]];

            NavMesh.SamplePosition(currentNode.transform.position, out NavMeshHit navHit, 1f, nmAreaMask);
            Vector3 newPos = navHit.position;

            //Debug.LogFormat("Moving to new position: from={0} to={1}", curPos, newPos);
            if (!nmAgent.SetDestination(newPos))
            {
                Debug.LogError("SetDestination() failed");
                return NodeState.FAILURE;
            }

            currentNodeNavPos = newPos;
            moving = true;
            return NodeState.RUNNING;
        }
    }

    public class UseBossNodeAbilitySequence : BTNode
    {

        private bool running;

        public UseBossNodeAbilitySequence()
        {
            running = false;
        }

        public override NodeState Eveluate()
        {
            object _bossNode = GetData("CurrentBossNode");
            if (_bossNode == null)
            {
                //Debug.LogError("CurrentBossNode was null!");
                return NodeState.FAILURE;
            }
            BossNode bossNode = (BossNode)_bossNode;

            if (running)
            {
                if (bossNode.SequenceCompleted())
                {
                    //Debug.Log("Ability sequence ended");
                    running = false;
                    ClearData("CurrentBossNode");
                    return NodeState.SUCCESS;
                }
            }
            else
            {
                //Debug.Log("Starting ability sequence");
                bossNode.ExecuteBossNodeSequence();
                running = true;
            }

            return NodeState.RUNNING;
        }
    }

    public class RotateTowards : BTNode
    {
        private Transform self;
        private Transform target;
        private float rotateSpeed;

        public RotateTowards(Transform self, Transform target, float rotateSpeed)
        {
            this.self = self;
            this.target = target;
            this.rotateSpeed = rotateSpeed;
        }

        public override NodeState Eveluate()
        {
            //Debug.Log("Rotating to face target");
            Vector3 dir = target.position - self.position;
            dir.y = 0;
            dir.Normalize();

            Quaternion angle = Quaternion.LookRotation(dir);
            // TODO: Return NodeState.RUNNING until rotation is complete
            self.rotation = Quaternion.Slerp(self.rotation, angle, rotateSpeed * Time.deltaTime);

            return NodeState.SUCCESS;
        }
    }
    #endregion BT Node for Boss
}
