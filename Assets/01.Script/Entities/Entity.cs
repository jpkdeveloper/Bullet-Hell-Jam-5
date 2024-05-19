using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Abilities;
using Weapons;
using UnityEngine.Events;
using UnityEngine.Animations;
using TMPro;
using Particles;

public interface IEntity : IDamagable
{
    public Guid TargetID { get; }
    public bool IsActive { get; }
    public EntitySO EntitySO { get; }
    public GameObject GameObject { get; }
    public Transform Transform { get; }
}

public interface IPlayer : IEntity 
{
    public bool ChangeWeapon(WeaponPrimarySO weaponPrimarySO);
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


    public abstract class Entity<T> : MonoBehaviour, IEntity where T : EntitySO
    {

        public virtual GameObject GameObject => gameObject;
        public virtual Transform Transform => gameObject.transform;
        public virtual EntitySO EntitySO { get; protected set; }
        public virtual Guid TargetID { get; protected set; }
        public bool IsActive { get; protected set; } = false;

        [Header("Model & Animation")]
        [SerializeField] protected Transform model;
        [SerializeField] protected Transform headAim;
        [SerializeField] protected Animator anim;
        [SerializeField] protected float turnSpeed = 360;
        [SerializeField, Range(1, 100)] protected float animationSpeed = 50;
        [SerializeField] protected ParticleSO deathParticles;

        [SerializeField, Header("Health UI")] protected HealthBar healthBar;
        [SerializeField] protected TMP_Text healthText;
        [SerializeField] protected RotationConstraint healthBarRotConstraint;

        [field: SerializeField, Header("Entity Weapon")] public WeaponPrimarySO WeaponPrimarySO { get; protected set; }
        public WeaponPrimary WeaponPrimary { get; protected set; }

        [SerializeField, ReadOnly, Header("CurrentStats")] protected int _currentHealth = 0;

        [SerializeField, ReadOnly, Header("MaxStats")] protected int _maxHealth = 0;
        public int MaxHealth { get => _maxHealth; }

        [SerializeField, ReadOnly] protected float movementSpeed = 1;

        [Header("Entity Events")]
        public UnityEvent<int> OnHealthChanged;

        public abstract int CurrentHealth { get; set; }

        protected virtual void Start()
        {
            ConstraintSource source = new ConstraintSource
            {
                sourceTransform = TextConstraint.Instance.transform,
                weight = 1,
            };

            healthBarRotConstraint.weight = 1;
            healthBarRotConstraint.AddSource(source);
            healthBarRotConstraint.constraintActive = true;

        }

        protected void SetMovementSpeed(float movementSpeed)
        {
            if (movementSpeed < 1) movementSpeed = 1;

            this.movementSpeed = movementSpeed;
            anim.speed = movementSpeed * (animationSpeed / 100.0f);
        }

        protected abstract void SetMaxHealth(int maxHealth);
        public abstract void UpdateEntityStats();

        public abstract bool Shoot(Vector3 pos);
        protected virtual void AssignEntity(T entitySO)
        {
            EntitySO = entitySO;
            TargetID = Guid.NewGuid();

            WeaponPrimary = new(WeaponPrimarySO, this);
            //Set as active before updating properties
            IsActive = true;

            UpdateEntityStats();
            CurrentHealth = _maxHealth;
        }

        private void OnValidate()
        {
            anim.speed = movementSpeed * (animationSpeed / 100.0f);
        }

        #region Destroy Setting
        [HideInInspector] public UnityEvent OnEntityDestroyed;

        protected virtual void DestroyEntity()
        {
            //Call OnDestroyed Events and remove all event listeners
            OnEntityDestroyed.Invoke();
            OnEntityDestroyed.RemoveAllListeners();
        }


        #endregion Destroy Setting


        protected virtual void Update()
        {
            //float world_input = model.transform.InverseTransformDirection(calculated_input.ToIso()).normalized * 2f;
            //anim.SetFloat("x", world_input.x);
            //anim.SetFloat("y", world_input.z);
        }
    }
}
    