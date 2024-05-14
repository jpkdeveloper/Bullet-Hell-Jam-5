using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Entities
{
    public class Enemy : Entity<EnemySO>
    {
        public override int CurrentHealth
        {
            set
            {
                if (!IsActive) return;

                _currentHealth = value;

                if (_currentHealth >= _maxHealth)
                {
                    _currentHealth = _maxHealth;
                    //HealthBar.ToggleHealthBar(false);
                }

                else if (_currentHealth <= 0)
                {
                    //ReturnEntity();
                }

                else
                {
                    //HealthBar.ToggleHealthBar(true);
                }

                //HealthBar.SetHealthBarValue(_currentHealth, _maxHealth);
            }

            get
            {
                return _currentHealth;
            }
        }

        protected override void SetMovementSpeed(int movementSpeed)
        {
            throw new System.NotImplementedException();
        }

        public override void AssignEntity(EnemySO enemySO)
        {
            base.AssignEntity(enemySO);

        }

        protected override void UpdateEntityStats()
        {
            int statValues = 0;

            foreach (StatUpgrade upgrade in EntityModifications.Instance.CurrentEnemyUpgrades[StatUpgradeType.Health])
            {
                statValues += upgrade.Value;
            }

            SetMaxHealth(EntitySO.DefaultHealth + statValues);

            foreach (StatUpgrade upgrade in EntityModifications.Instance.CurrentEnemyUpgrades[StatUpgradeType.MovementSpeed])
            {
                statValues += upgrade.Value;
            }

            SetMovementSpeed(EntitySO.DefaultHealth + statValues);
        }
    }
}