using Stats;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;
using UnityEngine.VFX;

namespace Abilities
{

    public class Ability
    {
        public IEntity Entity { get; private set; }

        public AbilitySO AbilitySO { get; private set; }

        public Stats<AbilityStatType, StatValue<AbilityStatType>> AbilityStats { get; private set; }

        public Ability(AbilitySO abilitySO, IEntity entity)
        {
            Entity = entity;
            AbilitySO = abilitySO;


            //VFXManager.Instance.InitializeAbilityVFX(abilitySO);

            InitAbilityStats();
        }

        public void Cast(Transform startTransform, IEntity target)
        {

            AbilityInitializer.Instance.Initialize(new(this, startTransform.position, target.Transform.position));
        }

        public void Cast(Transform startTransform, Transform target)
        {

            AbilityInitializer.Instance.Initialize(new(this, startTransform.position, target.position));
        }


        public void Cast(IEntity target)
        {

            AbilityInitializer.Instance.Initialize(new(this, target.Transform.position, target.Transform.position));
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