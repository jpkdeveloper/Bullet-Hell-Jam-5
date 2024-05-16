using Abilities;
using BehaviorTree;
using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace Entities
{
    public class Boss : Entity<BossSO>
    {
        public BossSO BossSO => (BossSO)EntitySO;

        [SerializeField, Header("Health UI")] HealthBar healthBar;
        [SerializeField] private RotationConstraint healthBarRotConstraint;

        [field: Header("Boss Abilities")]
        [field: SerializeField] public List<AbilityPrimarySO> DefaultAbilitiesSOList { get; private set; }
        private HashSet<AbilityPrimary> additionalAbilities = new(10);

        private Dictionary<AbilityPrimarySO, AbilityPrimary> bossAbilityMap = new();

        [Header("Scene Debug")]
        public BossSO BossSOTest;

        public override int CurrentHealth
        {
            set
            {
                if (!IsActive) return;

                _currentHealth = value;

                if (_currentHealth >= _maxHealth)
                {
                    _currentHealth = _maxHealth;
                    healthBar.ToggleHealthBar(false);
                }

                else if (_currentHealth <= 0)
                {
                    //EnemyManager.Instance.ReturnEnemyToPool(this);
                    DestroyEntity();
                }

                else
                {
                    healthBar.ToggleHealthBar(true);
                }

                healthBar.SetHealthBarValue(_currentHealth, _maxHealth);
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

                healthBar.ToggleHealthBar(false);
            }

            else
            {
                healthBar.ToggleHealthBar(true);
            }

            healthBar.SetHealthBarValue(_currentHealth, _maxHealth);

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

        }

        private void Update()
        {
            if (!IsActive) return;

        }

        protected override void SetMovementSpeed(int movementSpeed)
        {
            //ToDo
        }

        public void AssignBoss(BossSO enemySO)
        {
            AssignEntity(enemySO);
        }

        public override void UpdateEntityStats()
        {
            SetMaxHealth(EntityModifications.Instance.GetHealthModified(EntitySO));
            SetMovementSpeed(EntityModifications.Instance.GetMovementModified(EntitySO));
        }

        public void InsertEnemyAbility(AbilityPrimarySO abilityPrimarySO)
        {

            foreach (AbilityPrimary currentAbility in additionalAbilities)
            {
                if (abilityPrimarySO == currentAbility.AbilitySO)
                {
                    continue;
                }

                AbilityPrimary ability = new(abilityPrimarySO, this);
                additionalAbilities.Add(ability);
                bossAbilityMap.Add(abilityPrimarySO, ability);
            }
        }

        protected override void DestroyEntity()
        {
            base.DestroyEntity();

            if (BossSOTest != null)
            {
                Destroy(gameObject);
            }
        }

        public override void Shoot()
        {
            throw new System.NotImplementedException();
        }

        public void UseBossAbility(AbilityPrimarySO abilitySO, Vector3 pos)
        {
            if(bossAbilityMap.ContainsKey(abilitySO))
            {
                bossAbilityMap[abilitySO].Cast(pos);
            }
        }
    }

}