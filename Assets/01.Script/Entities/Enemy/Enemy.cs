using Abilities;
using BehaviorTree;
using Modifications;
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

        [SerializeField, Header("Health UI")] HealthBar healthBar;
        [SerializeField] private RotationConstraint healthBarRotConstraint;

        //Data for Behavior Tree AI
        Dictionary<string, object> _dataBT = new Dictionary<string, object>();
        public Dictionary<string, object> dataBT { get => _dataBT; }

        protected BTNode root;//Root Node

        [Header("Destroyed Reword")]
        [SerializeField] ItemCreator contentItems;
        [SerializeField, Range(0f, 100f)] float itemDropPercentage = 30f;

        [Header("Scene Debug")]
        public EnemySO EnemySOTest;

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

            if (EnemySOTest != null)
            {
                AssignEnemy(EnemySOTest);
            }

            root = SetUpBT();//Set Up the Behavior Tree Node

        }

        private void Update()
        {
            if(!IsActive) return;

            UpdateBT();
        }

        protected override void SetMovementSpeed(int movementSpeed)
        {
            //ToDo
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

            if (contentItems)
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