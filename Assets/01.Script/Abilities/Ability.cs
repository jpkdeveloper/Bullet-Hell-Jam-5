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
        CooldownReduction,
        AbilitySpeed,
        AbilitySize,
    };

    public abstract class Ability
    {
        public IEntity Entity { get; private set; }

        public AbilitySO AbilitySO { get; private set; }


        private Dictionary<AbilityStatType, float> currentAbilityStats = new()
        {
            [AbilityStatType.Damage] = 0,
            [AbilityStatType.CooldownReduction] = 0,
            [AbilityStatType.AbilitySpeed] = 0,
            [AbilityStatType.AbilitySize] = 0,
        };

        public Ability(AbilitySO abilitySO, IEntity entity)
        {
            Entity = entity;
            AbilitySO = abilitySO;
        }

        public void Cast(IEntity entity, Vector3 target)
        {

            AbilityInitializer.Instance.Initialize(new(this, entity.Transform, target));
        }

        public void Cast(IEntity entity)
        {

            AbilityInitializer.Instance.Initialize(new(this, entity.Transform, entity.Transform.position));
        }

        void UpdateAbilityStats()
        {
            //currentAbilityStats[AbilityStatType.Damage] = AbilitySO.AttributeData.Damage
            //    * Entity.CurrentAbilityUpgrades[AbilityStatType.Damage];
        }

        //public float GetAbilityStat(AbilityStatType abilityStatType)
        //{
        //    if (AbilityStats.TryGetValue(abilityStatType, out float value))
        //    {
        //        return value;
        //    }

        //    else
        //    {
        //        Debug.Log("BaseAbility: StatValue does not exist in list");
        //        return 0;
        //    }
        //}
    }
}