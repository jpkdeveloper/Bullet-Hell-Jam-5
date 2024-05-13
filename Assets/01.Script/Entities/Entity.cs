using NaughtyAttributes;
using Modifications;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public interface IEntity : IDamagable
{
    public Guid TargetID { get; }
    public bool IsActive { get; }
    public GameObject GameObject { get; }
    public Transform Transform { get; }
    public Stats<EntityStatType, StatValue<EntityStatType>> EntityStats { get; }
    public Stats<AbilityStatType, StatValue<AbilityStatType>> AbilityStats { get; }
}

namespace Entities
{

    public abstract class Entity<T> : MonoBehaviour, IEntity where T: EntitySO
    {
        [SerializeField, Header("Debug")] public T TestSO;

        public virtual GameObject GameObject => gameObject;
        public virtual Transform Transform => gameObject.transform;
        public virtual EntitySO EntitySO { get; protected set; }
        public virtual Guid TargetID { get; protected set; }
        public bool IsActive { get; protected set; } = false;

        //Can be used for an upgrade system, but until then we only need to read from the SO
        public Stats<EntityStatType, StatValue<EntityStatType>> EntityStats { get; protected set; }
        public Stats<AbilityStatType, StatValue<AbilityStatType>> AbilityStats { get; protected set; }


        [SerializeField, ReadOnly, Header("Health")] protected float _maxHealth = 1;
        [SerializeField, ReadOnly] protected float _currentHealth = 1;

        [SerializeField, ReadOnly, Header("Movement")] protected float maxMovementSpeed = 1;
        [SerializeField, ReadOnly] protected float _currentMovement = 1;

        public abstract float CurrentHealth { get; set; }
        public abstract float MaxHealth { get; set; }
        public abstract float MovementSpeed { get; set; }

        public virtual void Start()
        {
            if(EntitySO == null && TestSO != null)
            {
                AssignEntity(TestSO);
            }
        }

        public virtual void AssignEntity(T entitySO)
        {
            EntitySO = entitySO;
            TargetID = Guid.NewGuid();


            maxMovementSpeed = EntitySO.MaxMovementSpeed;

            MaxHealth = entitySO.MaxHealth;
            MovementSpeed = entitySO.MovementSpeed;
            CurrentHealth = MaxHealth;

            IsActive = true;
        }
    }
}
