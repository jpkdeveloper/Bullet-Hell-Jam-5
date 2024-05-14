using NaughtyAttributes;
using Modifications;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Abilities;
using static UnityEngine.EventSystems.EventTrigger;

public interface IEntity : IDamagable
{
    public Guid TargetID { get; }
    public bool IsActive { get; }
    public GameObject GameObject { get; }
    public Transform Transform { get; }
}

namespace Entities
{
    public enum EntityStatType
    {
        Health,
        MovementSpeed,
    }


    public abstract class Entity<T> : MonoBehaviour, IEntity where T: EntitySO
    {
        [SerializeField, Header("Debug")] public T TestSO;

        public virtual GameObject GameObject => gameObject;
        public virtual Transform Transform => gameObject.transform;
        public virtual EntitySO EntitySO { get; protected set; }
        public virtual Guid TargetID { get; protected set; }
        public bool IsActive { get; protected set; } = false;


        [SerializeField, ReadOnly, Header("CurrentStats")] protected int _currentHealth = 0;

        [SerializeField, ReadOnly, Header("MaxStats")] protected int _maxHealth = 0;
        [SerializeField, ReadOnly] protected int _maxMovementSpeed = 0;

        [SerializeField, ReadOnly, Header("Upgrades")] protected int _maxHealthUpgrade = 0;
        [SerializeField, ReadOnly] protected int _movementSpeedUpgrade = 0;
        [SerializeField, ReadOnly] protected int _damageUpgrade = 0;
        [SerializeField, ReadOnly] protected int _fireSpeedUpgrade = 0;
        [SerializeField, ReadOnly] protected int _projectileSpeedUpgrade = 0;
        [SerializeField, ReadOnly] protected int _projectileSizeUpgrade = 0;

        public abstract int CurrentHealth { get; set; }

        public virtual void Start()
        {
            if(EntitySO == null && TestSO != null)
            {
                AssignEntity(TestSO);
            }
        }

        protected void SetMaxHealth(int maxHealth)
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

                //HealthBar.ToggleHealthBar(false);
            }

            else
            {
                //HealthBar.ToggleHealthBar(true);
            }

            //HealthBar.SetHealthBarValue(_currentHealth, _maxHealth);
            
        }

        protected abstract void SetMovementSpeed(int movementSpeed);

        protected abstract void UpdateEntityStats();

        public virtual void AssignEntity(T entitySO)
        {
            EntitySO = entitySO;
            TargetID = Guid.NewGuid();

            //SetMaxHealth(entitySO.DefaultHealth);
            //SetMovementSpeed(entitySO.DefaultMovementSpeed);

            //CurrentHealth = _maxHealth;

            IsActive = true;
        }
    }
}
