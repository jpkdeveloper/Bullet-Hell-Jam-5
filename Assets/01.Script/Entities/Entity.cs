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
    public enum EntityType
    {
        Player,
        Enemy,
    }


    public enum EntityStatType
    {
        Health,
        MovementSpeed,
    }


    public abstract class Entity<T> : MonoBehaviour, IEntity where T: EntitySO
    {

        public virtual GameObject GameObject => gameObject;
        public virtual Transform Transform => gameObject.transform;
        public virtual T EntitySO { get; protected set; }
        public virtual Guid TargetID { get; protected set; }
        public bool IsActive { get; protected set; } = false;


        [SerializeField, ReadOnly, Header("CurrentStats")] protected int _currentHealth = 0;

        [SerializeField, ReadOnly, Header("MaxStats")] protected int _maxHealth = 0;
        [SerializeField, ReadOnly] protected int _maxMovementSpeed = 0;

        public abstract int CurrentHealth { get; set; }

        protected virtual void Start() { }
        protected abstract void SetMaxHealth(int maxHealth);
        protected abstract void SetMovementSpeed(int movementSpeed);
        public abstract void UpdateEntityStats();
        protected virtual void AssignEntity(T entitySO)
        {
            EntitySO = entitySO;
            TargetID = Guid.NewGuid();

            //Set as active before updating properties
            IsActive = true;

            UpdateEntityStats();
            CurrentHealth = _maxHealth;
        }
    }
}
