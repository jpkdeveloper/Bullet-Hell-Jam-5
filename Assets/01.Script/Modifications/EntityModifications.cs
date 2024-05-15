using Abilities;
using Entities;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Modifications
{
    public enum StatModType
    {
        Health,
        MovementSpeed,
        Damage,
        CooldownReduction,
        AbilitySpeed,
        AbilitySize,
    }

    [Serializable]
    public class StatModifier 
    {
        //Stat mods are represented as integers which are then modified by EntityUpgradeValues for a final value

        [field: SerializeField] public EntityType EntityType { get; private set; }
        [field: SerializeField] public StatModType StatModType { get; private set; }
        [field: SerializeField] public int Value { get; private set; }
    }


    public class EntityModifications : StaticInstance<EntityModifications>
    {
        [Serializable]
        public class EntityUpgradeValues
        {
            //These values represent the increase PER upgrade for every upgrade a player or enemy may have received

            [field: SerializeField, InfoBox("Values Per StatModifier", EInfoBoxType.Normal), Header("Flat Increased Values"), Range(1, 100)] 
            public int Health{ get; private set; } = 1;
            [field: SerializeField, Range(1, 100)] public int MovementSpeed { get; private set; } = 1;
            [field: SerializeField, Range(1, 100)] public int Damage { get; private set; } = 1;


            [field: SerializeField, Header("Percent Increased Values"), Range(1, 100)]
            public float CooldownReduction { get; private set; } = 1;
            [field: SerializeField, Range(1f, 100)] public float AbilitySpeed { get; private set; } = 1;
            [field: SerializeField, Range(1f, 100)] public float AbilitySize { get; private set; } = 1;
        }

        private Dictionary<StatModType, HashSet<StatModifier>> currentPlayerModifiers = new()
        {
            [StatModType.Health] = new(),
            [StatModType.MovementSpeed] = new(),
            [StatModType.Damage] = new(),
            [StatModType.CooldownReduction] = new(),
            [StatModType.AbilitySpeed] = new(),
            [StatModType.AbilitySize] = new(),
        };

        private Dictionary<StatModType, HashSet<StatModifier>> currentEnemyModifiers = new()
        {
            [StatModType.Health] = new(),
            [StatModType.MovementSpeed] = new(),
            [StatModType.Damage] = new(),
            [StatModType.CooldownReduction] = new(),
            [StatModType.AbilitySpeed] = new(),
            [StatModType.AbilitySize] = new(),
        };


        [field: SerializeField] private EntityUpgradeValues playerModifierValues;
        [field: SerializeField, Space] private EntityUpgradeValues enemyModifierValues;

        [field: SerializeField, Header("Debug")] private StatModifier StatModifierToAdd;

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        private void AddTestModifiers()
        {
            InsertStatModifier(StatModifierToAdd);
        }

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        private void RemoveAllModifiers()
        {
            foreach (HashSet<StatModifier> modifierSet in currentPlayerModifiers.Values)
            {
                modifierSet.Clear();
            }

            foreach (HashSet<StatModifier> modifierSet in currentEnemyModifiers.Values)
            {
                modifierSet.Clear();
            }

            PlayerManager.Instance.Player.UpdateEntityStats();
            EnemyManager.Instance.UpdateActiveEnemyModifiedStats();
        }

        public bool InsertStatModifier(StatModifier statModifier)
        {
            if(statModifier.EntityType == EntityType.Player)
            {
                if (!currentPlayerModifiers[statModifier.StatModType].Add(statModifier))
                {

#if UNITY_EDITOR
                    Debug.LogError("StatModifier has already been added");
#endif
                    return false;
                }

                PlayerManager.Instance.Player.UpdateEntityStats();
                EnemyManager.Instance.UpdateActiveEnemyModifiedStats();

                return true;
            }

            else //EntityType == EntityType.Enemy
            {
                if (!currentEnemyModifiers[statModifier.StatModType].Add(statModifier))
                {

#if UNITY_EDITOR
                    Debug.LogError("StatModifier has already been added");
#endif
                    return false;
                }

                PlayerManager.Instance.Player.UpdateEntityStats();
                EnemyManager.Instance.UpdateActiveEnemyModifiedStats();

                return true;
            }
        }

        public int GetHealthModified(EntitySO entitySO)
        {
            var upgradeDict = RelativeEntityModifiers(entitySO);
            var upgradeValues = RelativeModifierValues(entitySO);

            int upgrades = 0;

            foreach(StatModifier statModifier in upgradeDict[StatModType.Health])
            {
                upgrades += statModifier.Value;
            }

            return (upgrades * upgradeValues.Health) + entitySO.DefaultHealth;
        }

        public int GetMovementModified(EntitySO entitySO)
        {
            var upgradeDict = RelativeEntityModifiers(entitySO);
            var upgradeValues = RelativeModifierValues(entitySO);

            int upgrades = 0;

            foreach (StatModifier statModifier in upgradeDict[StatModType.MovementSpeed])
            {
                upgrades += statModifier.Value;
            }

            return (upgrades * upgradeValues.MovementSpeed) + entitySO.DefaultMovementSpeed;
        }

        public int GetDamageModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var upgradeDict = RelativeEntityModifiers(entitySO);
            var upgradeValues = RelativeModifierValues(entitySO);

            int upgrades = 0;

            foreach (StatModifier statModifier in upgradeDict[StatModType.Damage])
            {
                upgrades += statModifier.Value;
            }

            return (upgrades * upgradeValues.Damage) + abilitySO.AttributeData.Damage;
        }

        public float GetCooldownModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var upgradeDict = RelativeEntityModifiers(entitySO);
            var upgradeValues = RelativeModifierValues(entitySO);

            int upgrades = 0;

            foreach (StatModifier statModifier in upgradeDict[StatModType.CooldownReduction])
            {
                upgrades += statModifier.Value;
            }

            return (1 - (upgrades * (upgradeValues.CooldownReduction / 100))) * abilitySO.AttributeData.Cooldown;
        }

        public float GetAbilitySpeedModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var upgradeDict = RelativeEntityModifiers(entitySO);
            var upgradeValues = RelativeModifierValues(entitySO);

            int upgrades = 0;

            foreach (StatModifier statModifier in upgradeDict[StatModType.AbilitySpeed])
            {
                upgrades += statModifier.Value;
            }

            return abilitySO.MovementData.BaseSpeed * (1 + (upgrades * upgradeValues.AbilitySpeed / 100));
        }

        public float GetAbilitySizeModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var upgradeDict = RelativeEntityModifiers(entitySO);
            var upgradeValues = RelativeModifierValues(entitySO);

            int upgrades = 0;

            foreach (StatModifier statModifier in upgradeDict[StatModType.AbilitySize])
            {
                upgrades += statModifier.Value;
            }

            return abilitySO.SizeData.BaseSize * (1 + (upgrades * upgradeValues.AbilitySize / 100));
        }


        private Dictionary<StatModType, HashSet<StatModifier>> RelativeEntityModifiers(EntitySO entitySO)
        {
            if (entitySO is PlayerSO)
            {
                return currentPlayerModifiers;
            }

            else //entitySO is EnemySO
            {
                return currentEnemyModifiers;
            }
        }

        private EntityUpgradeValues RelativeModifierValues(EntitySO entitySO)
        {
            if (entitySO is PlayerSO)
            {
                return playerModifierValues;
            }

            else //entitySO is EnemySO
            {
                return enemyModifierValues;
            }
        }
    }

}