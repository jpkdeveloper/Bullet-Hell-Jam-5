using Abilities;
using Entities;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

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
        //Stat mods are represented as integers which are then modified by EntitymodValues for a final value

        [field: SerializeField] public EntityType EntityType { get; private set; }
        [field: SerializeField] public StatModType StatModType { get; private set; }
        [field: SerializeField] public int Value { get; private set; }
    }


    public class EntityModifications : StaticInstance<EntityModifications>
    {
        [Serializable]
        public class StatValueConstraints
        {
            [field: InfoBox("Min/Max Global Constraint Values", EInfoBoxType.Normal), Space]
            [field: SerializeField, MinMaxSlider(1, 10000)]
            public Vector2Int Health { get; private set; } = new(1,1);

            [field: SerializeField, MinMaxSlider(1, 20)]
            public Vector2Int Damage { get; private set; } = new(1, 1);

            [field: SerializeField, MinMaxSlider(1, 20)]
            public Vector2 MovementSpeed { get; private set; } = new(1, 1);

            [field: SerializeField, MinMaxSlider(0.1f, 120)]
            public Vector2 Cooldown { get; private set; } = new(1, 1);

            [field: SerializeField, MinMaxSlider(0.1f, 35)]
            public Vector2 AbilitySpeed { get; private set; } = new(1, 1);

            [field: SerializeField, MinMaxSlider(0.25f, 10)]
            public Vector2 AbilitySize { get; private set; } = new(1, 1);
        }

        [Serializable]
        public class EntityModValues
        {
            //These values represent the increase PER upgrade for every upgrade a player or enemy may have received

            [field: InfoBox("Values Per StatModifier", EInfoBoxType.Normal)] 
            [field: SerializeField, Header("Flat Increased Values"), Range(1, 100), ]
            public int Health { get; private set; } = 1;
            [field: SerializeField, Range(1, 100)] public int Damage { get; private set; } = 1;


            [field: SerializeField, Header("Percent Increased Values"), Range(1, 100)]
            public float CooldownReduction { get; private set; } = 1;
            [field: SerializeField, Range(1, 100)] public float MovementSpeed { get; private set; } = 1;
            [field: SerializeField, Range(1f, 100)] public float AbilitySpeed { get; private set; } = 1;
            [field: SerializeField, Range(1f, 100)] public float AbilitySize { get; private set; } = 1;
        }

        private Dictionary<StatModType, List<StatModifier>> currentPlayerModifiers = new()
        {
            [StatModType.Health] = new(),
            [StatModType.MovementSpeed] = new(),
            [StatModType.Damage] = new(),
            [StatModType.CooldownReduction] = new(),
            [StatModType.AbilitySpeed] = new(),
            [StatModType.AbilitySize] = new(),
        };

        private Dictionary<StatModType, List<StatModifier>> currentEnemyModifiers = new()
        {
            [StatModType.Health] = new(),
            [StatModType.MovementSpeed] = new(),
            [StatModType.Damage] = new(),
            [StatModType.CooldownReduction] = new(),
            [StatModType.AbilitySpeed] = new(),
            [StatModType.AbilitySize] = new(),
        };


        [field: Header("Player Settings")]
        [field: SerializeField] public StatValueConstraints PlayerStatConstraints { get; private set; }
        [field: SerializeField] public EntityModValues PlayerModifierValues { get; private set; }

        [field: Header("Enemy Settings")]
        [field: SerializeField] public StatValueConstraints EnemyStatConstraints { get; private set; }
        [field: SerializeField] public EntityModValues EnemyModifierValues { get; private set; }


        [field: SerializeField, Header("Debug")] private StatModifier StatModifierToAdd;

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        private void AddTestModifiers()
        {
            InsertStatModifier(StatModifierToAdd);
        }

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        private void RemoveAllModifiers()
        {
            foreach (List<StatModifier> modifierSet in currentPlayerModifiers.Values)
            {
                modifierSet.Clear();
            }

            foreach (List<StatModifier> modifierSet in currentEnemyModifiers.Values)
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
                currentPlayerModifiers[statModifier.StatModType].Add(statModifier);

                /*
                if (!currentPlayerModifiers[statModifier.StatModType].Add(statModifier))
                {
#if UNITY_EDITOR
                    Debug.LogError("StatModifier has already been added");
#endif
                    return false;
                }
                */
            }

            else //EntityType == EntityType.Enemy
            {
                currentEnemyModifiers[statModifier.StatModType].Add(statModifier);

                /*
                if (!currentEnemyModifiers[statModifier.StatModType].Add(statModifier))
                {
#if UNITY_EDITOR
                    Debug.LogError("StatModifier has already been added");
#endif
                    return false;
                }
                */
            }

            PlayerManager.Instance.Player.UpdateEntityStats();
            EnemyManager.Instance.UpdateActiveEnemyModifiedStats();

            return true;
        }

        private struct RelativeEntityData
        {
            public Dictionary<StatModType, List<StatModifier>> Modifiers;
            public EntityModValues ModValues;
            public StatValueConstraints Constraints;
        }

        private RelativeEntityData GetRelativeEntityData(EntitySO entitySO)
        {
            Dictionary<StatModType, List<StatModifier>> modDict;
            EntityModValues modValues;
            StatValueConstraints constraints;

            if (entitySO is PlayerSO)
            {
                modDict = currentPlayerModifiers;
                modValues = PlayerModifierValues;
                constraints = PlayerStatConstraints;
            }

            else // entitySO is EnemySO or BossSO
            {
                modDict = currentEnemyModifiers;
                modValues = EnemyModifierValues;
                constraints = EnemyStatConstraints;
            }

            return new RelativeEntityData
            {
                Modifiers = modDict,
                ModValues = modValues,
                Constraints = constraints
            };
        }

        public int GetHealthModified(EntitySO entitySO)
        {
            var relativeData = GetRelativeEntityData(entitySO);

            int upgrades = 0;
            foreach (StatModifier statModifier in relativeData.Modifiers[StatModType.Health])
            {
                upgrades += statModifier.Value;
            }

            int modifiedValue = (upgrades * relativeData.ModValues.Health) + entitySO.DefaultHealth;
            return ClampValue(modifiedValue, relativeData.Constraints.Health.x, relativeData.Constraints.Health.y);
        }

        public float GetMovementModified(EntitySO entitySO)
        {
            var relativeData = GetRelativeEntityData(entitySO);

            int upgrades = 0;
            foreach (StatModifier statModifier in relativeData.Modifiers[StatModType.MovementSpeed])
            {
                upgrades += statModifier.Value;
            }

            float modifiedValue = entitySO.DefaultMovementSpeed * (1 + (upgrades * relativeData.ModValues.AbilitySpeed / 100));
            return ClampValue(modifiedValue, relativeData.Constraints.MovementSpeed.x, relativeData.Constraints.MovementSpeed.y);
        }

        public int GetDamageModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var relativeData = GetRelativeEntityData(entitySO);

            int upgrades = 0;
            foreach (StatModifier statModifier in relativeData.Modifiers[StatModType.Damage])
            {
                upgrades += statModifier.Value;
            }

            int modifiedValue = (upgrades * relativeData.ModValues.Damage) + abilitySO.AttributeData.Damage;
            return ClampValue(modifiedValue, relativeData.Constraints.Damage.x, relativeData.Constraints.Damage.y);
        }

        public float GetCooldownModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var relativeData = GetRelativeEntityData(entitySO);

            int upgrades = 0;
            foreach (StatModifier statModifier in relativeData.Modifiers[StatModType.CooldownReduction])
            {
                upgrades += statModifier.Value;
            }

            float modifiedValue = (1 - (upgrades * (relativeData.ModValues.CooldownReduction / 100))) * abilitySO.AttributeData.Cooldown;
            return ClampValue(modifiedValue, relativeData.Constraints.Cooldown.x, relativeData.Constraints.Cooldown.y);
        }

        public float GetAbilitySpeedModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var relativeData = GetRelativeEntityData(entitySO);

            int upgrades = 0;
            foreach (StatModifier statModifier in relativeData.Modifiers[StatModType.AbilitySpeed])
            {
                upgrades += statModifier.Value;
            }

            float modifiedValue = abilitySO.MovementData.BaseSpeed * (1 + (upgrades * relativeData.ModValues.AbilitySpeed / 100));
            return ClampValue(modifiedValue, relativeData.Constraints.AbilitySpeed.x, relativeData.Constraints.AbilitySpeed.y);
        }

        public float GetAbilitySizeModified(EntitySO entitySO, AbilitySO abilitySO)
        {
            var relativeData = GetRelativeEntityData(entitySO);

            int upgrades = 0;
            foreach (StatModifier statModifier in relativeData.Modifiers[StatModType.AbilitySize])
            {
                upgrades += statModifier.Value;
            }

            float modifiedValue = abilitySO.SizeData.BaseSize * (1 + (upgrades * relativeData.ModValues.AbilitySize / 100));
            return ClampValue(modifiedValue, relativeData.Constraints.AbilitySize.x, relativeData.Constraints.AbilitySize.y);
        }

        private int ClampValue(int value, int min, int max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        private float ClampValue(float value, float min, float max)
        {
            return value < min ? min : (value > max ? max : value);
        }
    }

}