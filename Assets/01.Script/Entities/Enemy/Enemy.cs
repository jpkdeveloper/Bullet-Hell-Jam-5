using Abilities;
using BehaviorTree;
using Modifications;
using Particles;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using Weapons;

namespace Entities
{
    public class Enemy : Entity<EnemySO> , IBTMachine//Using Behavior Tree AI
    {
        public EnemySO EnemySO => (EnemySO)EntitySO;

        //Data for Behavior Tree AI
        Dictionary<string, object> _dataBT = new Dictionary<string, object>();
        public Dictionary<string, object> dataBT { get => _dataBT; }

        protected BTNode root;//Root Node

        [Header("Destroyed Reword")]
        [SerializeField] ItemCreator contentItems;
        [SerializeField, Range(0f, 100f)] float itemDropPercentage = 30f;

        [Space(5f)]
        [SerializeField] List<GameObject> valuableItems;
        [SerializeField, Range(0f, 100f)] float valuableItemDropPercentage = 5f;

        [Header("Scene Debug")]
        public EnemySO EnemySOTest;

        public override int CurrentHealth
        {
            set
            {
                if (!IsActive) return;

                if (_currentHealth > value) HitEffect();
                else if(_currentHealth < value) HealEffect();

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
                    var system = ParticleManager.Instance.RequestParticleSystem(deathParticles);
                    system.SetOrientation(transform.position, transform.rotation);
                    system.Activate();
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
            base.Start();

            if (EnemySOTest != null)
            {
                AssignEnemy(EnemySOTest);
            }

            root = SetUpBT();//Set Up the Behavior Tree Node

        }

        protected override void Update()
        {
            base.Update();

            if(!IsActive) return;

            UpdateBT();
        }

        public override bool Shoot(Vector3 pos)
        {
            throw new System.NotImplementedException();
        }


        public void AssignEnemy(EnemySO enemySO)
        {
            AssignEntity(enemySO);
        }

        public override void UpdateEntityStats()
        {
            SetMaxHealth(EntityModifications.Instance.GetHealthModified(EntitySO));
            SetMovementSpeed(EntityModifications.Instance.GetMovementModified(EntitySO));

            WeaponPrimary.Ability.UpdateAbilityStats();
        }

        protected override void DestroyEntity()
        {
            base.DestroyEntity();

            if(Random.Range(0f, 100f) < valuableItemDropPercentage)
            {
                Instantiate(valuableItems[Random.Range(0, valuableItems.Count)],this.transform.position,Quaternion.identity);
            }
            else if (contentItems)
            {
                if (Random.Range(0f, 100f) < itemDropPercentage)
                {
                    contentItems.CreateItem(transform.position);
                }
            }

            if (EnemySOTest != null)
            {
                Destroy(gameObject);
            }
            else EnemyManager.Instance.ReturnEnemyToPool(this);
            
        }


        #region Anim Setting
        public void SetAnimVecter(Vector2 vec)
        {
            anim.SetFloat("x", vec.x);
            anim.SetFloat ("y", vec.y);
        }


        #endregion Anim Setting

        #region BT Setting

        protected void UpdateBT()
        {
            if(root != null)
            {
                root.Eveluate();
            }
        }

        protected virtual BTNode SetUpBT() => null;

        #endregion BT Setting

    }
}