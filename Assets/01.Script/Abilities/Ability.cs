using Modifications;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;
using UnityEngine.VFX;

namespace Abilities
{
    public enum AbilityStatType
    {
        Damage,
        Cooldown,
        AbilitySpeed,
        AbilitySize,
    };

    public abstract class Ability
    {
        public IEntity Entity { get; private set; }

        public AbilitySO AbilitySO { get; private set; }

        public float CurrentCooldown { get; private set; } = 0;

        private Dictionary<AbilityStatType, float> currentAbilityStats = new()
        {
            [AbilityStatType.Damage] = 0,
            [AbilityStatType.Cooldown] = 0,
            [AbilityStatType.AbilitySpeed] = 0,
            [AbilityStatType.AbilitySize] = 0,
        };

        public Ability(AbilitySO abilitySO, IEntity entity)
        {
            Entity = entity;
            AbilitySO = abilitySO;

            UpdateAbilityStats();
        }

        public bool TryCast(Vector3 target, out Coroutine abilityCoroutine)
        {
            abilityCoroutine = null;

            if (Time.time >= CurrentCooldown)
            {
                CurrentCooldown = Time.time + currentAbilityStats[AbilityStatType.Cooldown];

                abilityCoroutine = AbilityInitializer.Instance.Initialize(new(this, Entity.Transform, target));
                return true;
            }

            return false;
        }

        void UpdateAbilityStats()
        {
            SetDamage(EntityModifications.Instance.GetDamageModified(Entity.EntitySO, AbilitySO));
            SetCooldown(EntityModifications.Instance.GetCooldownModified(Entity.EntitySO, AbilitySO));
            SetAbilitySpeed(EntityModifications.Instance.GetAbilitySpeedModified(Entity.EntitySO, AbilitySO));
            SetAbilitySize(EntityModifications.Instance.GetAbilitySizeModified(Entity.EntitySO, AbilitySO));
        }

        public void SetDamage(int damage)
        {
            if(damage < 1) damage = 1;

            currentAbilityStats[AbilityStatType.Damage] = damage;
        }

        public void SetCooldown(float cooldown)
        {
            if (cooldown < 0.1f) cooldown = 0.1f;

            currentAbilityStats[AbilityStatType.Cooldown] = cooldown;
        }

        public void SetAbilitySpeed(float abilitySpeed)
        {
            if (abilitySpeed < 1f) abilitySpeed = 1f;

            currentAbilityStats[AbilityStatType.AbilitySpeed] = abilitySpeed;
        }

        public void SetAbilitySize(float abilitySize)
        {
            if (abilitySize < 0.1f) abilitySize = 0.1f;

            currentAbilityStats[AbilityStatType.AbilitySize] = abilitySize;
        }
    }
}