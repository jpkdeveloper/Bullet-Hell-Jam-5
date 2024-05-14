using Abilities;
using Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Modifications
{
    public enum StatUpgradeType
    {
        Health,
        MovementSpeed,
        Damage,
        CooldownReduction,
        AbilitySpeed,
        AbilitySize,
    }

    public abstract class StatUpgrade 
    {
        [field: SerializeField] public StatUpgradeType EntityUpgradeType { get; private set; }
        [field: SerializeField] public int Value { get; private set; }
    }


    public class EntityModifications : StaticInstance<EntityModifications>
    {
        [Serializable]
        public class EntityUpgradeValues
        {
            [field: SerializeField] public int HealthPerUpgrade { get; private set; } = 0;
            [field: SerializeField] public int MovementSpeedPerUpgrade { get; private set; } = 0;

            [field: SerializeField] public int DamagePerUpgrade { get; private set; } = 0;
            [field: SerializeField] public float CooldownReductionPerUpgrade { get; private set; } = 0;
            [field: SerializeField] public float AbilitySpeedPerUpgrade { get; private set; } = 0;
            [field: SerializeField] public float AbilitySizePerUpgrade { get; private set; } = 0;
        }

        [field: SerializeField] public EntityUpgradeValues PlayerUpgradeValues { get; private set; }
        [field: SerializeField] public EntityUpgradeValues EnemyUpgradeValues { get; private set; }


        public Dictionary<StatUpgradeType, List<StatUpgrade>> CurrentPlayerUpgrades = new()
        {
            [StatUpgradeType.Health] = new(),
            [StatUpgradeType.MovementSpeed] = new(),
            [StatUpgradeType.Damage] = new(),
            [StatUpgradeType.CooldownReduction] = new(),
            [StatUpgradeType.AbilitySpeed] = new(),
            [StatUpgradeType.AbilitySize] = new(),
        };

        public Dictionary<StatUpgradeType, List<StatUpgrade>> CurrentEnemyUpgrades = new()
        {
            [StatUpgradeType.Health] = new(),
            [StatUpgradeType.MovementSpeed] = new(),
            [StatUpgradeType.Damage] = new(),
            [StatUpgradeType.CooldownReduction] = new(),
            [StatUpgradeType.AbilitySpeed] = new(),
            [StatUpgradeType.AbilitySize] = new(),
        };
    }

}