using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Entities
{
    public class Enemy : Entity<EnemySO>
    {
        public override float CurrentHealth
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

        public override float MaxHealth
        {
            get { return _maxHealth; }

            set
            {
                if (!IsActive) return;

                _maxHealth = value;

                if (_maxHealth < 1)
                {
                    _maxHealth = 1;
                }

                if (_currentHealth >= _maxHealth)
                {
                    _currentHealth = _maxHealth;

                    //HealthBar.ToggleHealthBar(false);
                }

                else
                {
                    //HealthBar.ToggleHealthBar(true);
                }

                //HealthBar.SetHealthBarValue(_currentHealth, _maxHealth);
            }
        }

        public override float MovementSpeed
        {
            set
            {
                _currentMovement = value;

                if (_currentMovement > maxMovementSpeed)
                {
                    _currentMovement = maxMovementSpeed;
                }

                if (_currentMovement <= 0)
                {
                    _currentMovement = 0.1f;
                }

                //Navmesh stuff
                //NavMeshAgent.speed = _currentMovement;
            }

            get
            {
                return _currentMovement;
            }
        }

        public override void AssignEntity(EnemySO enemySO)
        {
            base.AssignEntity(enemySO);

        }
    }
}