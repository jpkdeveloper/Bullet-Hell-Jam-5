using Modifications;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;
using UnityEngine.VFX;

namespace Abilities
{

    public abstract class Ability
    {
        public IEntity Entity { get; private set; }

        public AbilitySO AbilitySO { get; private set; }

        //For upgrades if we implement them; otherwise read directly from SO
        public Stats<AbilityStatType, StatValue<AbilityStatType>> AbilityStats { get; private set; }

        public Ability(AbilitySO abilitySO, IEntity entity)
        {
            Entity = entity;
            AbilitySO = abilitySO;


            InitAbilityStats();
        }

        public void Cast(IEntity entity, Vector3 target)
        {

            AbilityInitializer.Instance.Initialize(new(this, entity.Transform, target));
        }

        public void Cast(IEntity entity)
        {

            AbilityInitializer.Instance.Initialize(new(this, entity.Transform, entity.Transform.position));
        }

        void InitAbilityStats()
        {
            AbilityStats = AbilitySO.GetBaseStats();
        }

        public float GetAbilityStat(AbilityStatType abilityStatType)
        {
            if (AbilityStats.TryGetValue(abilityStatType, out float value))
            {
                return value;
            }

            else
            {
                Debug.Log("BaseAbility: StatValue does not exist in list");
                return 0;
            }
        }
    }
}