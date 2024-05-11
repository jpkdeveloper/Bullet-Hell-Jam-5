using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Stats
{

    public enum EntityStatType
    {
        MaxHealth,
        MovementSpeed,
    }

    [Flags]
    public enum EntityStatFlags
    {
        None = 0,
        MaxHealth = 1 << 0,
        MovementSpeed = 1 << 1,
    }


    public enum AbilityStatType
    {
        Duration,
        Size,
        Speed,
        AbilityAmount,
        Chains,
        ChainRange,
    };

    [Flags]
    public enum AbilityStatFlags
    {
        None = 0,
        Duration = 1 << 0,
        Size = 1 << 1,
        Speed = 1 << 2,
        AbilityAmount = 1 << 3,
        Chains = 1 << 4,
        ChainRange = 1 << 5,
    }

    public enum StatValueType
    {
        Flat = 0,
        PercentAccumulate = 100,
        PercentMulti = 200,
    }

    [Serializable]
    public class StatValue<T> where T : Enum
    {

        public StatValue(T statType, StatValueType valueModType, float value)
        {
            StatType = statType;
            StatValueType = valueModType;
            Value = value;
        }

        [field: SerializeField] public T StatType { get; private set; }
        [field: SerializeField] public StatValueType StatValueType { get; private set; }
        [field: SerializeField] public float Value { get; private set; }
    }


    [Serializable]
    public class AbilityStatValue : StatValue<AbilityStatType>
    {
        public AbilityStatValue(AbilityStatType statType, StatValueType valueType, float value)
            : base(statType, valueType, value) { }

    }


    [Serializable]
    public class EntityStatValue : StatValue<EntityStatType>
    {
        public EntityStatValue(EntityStatType statType, StatValueType valueType, float value)
            : base(statType, valueType, value) { }
    }
    

    public class Stats<E, T>
        where E : Enum
        where T : StatValue<E>
    {
        Dictionary<E, List<T>> modDict = new();
        Dictionary<E, float> valueDict = new();

        public Stats<E, T> Clone()
        {
            Stats<E, T> clone = new();

            foreach (var kvp in modDict)
            {
                clone.modDict[kvp.Key] = new List<T>(kvp.Value);
            }

            foreach (var kvp in valueDict)
            {
                clone.valueDict[kvp.Key] = kvp.Value;
            }

            return clone;
        }

        public virtual bool TryAddStatType(E statType)
        {
            if (modDict.ContainsKey(statType))
            {
                return false;
            }

            modDict.Add(statType, new());
            valueDict.Add(statType, new());

            return true;
        }

        public virtual List<E> GetStatTypes()
        {
            List<E> statTypes = new(valueDict.Count);

            foreach (E statType in valueDict.Keys)
            {
                statTypes.Add(statType);
            }

            return statTypes;
        }

        public virtual bool ContainsStatValue(StatValue<E> statValue)
        {

            if (modDict.ContainsKey(statValue.StatType)
                && modDict[statValue.StatType].Contains(statValue))
            {
                return true;
            }

            return false;
        }

        public virtual bool AddStatValue(T statValue)
        {

            if (!modDict.ContainsKey(statValue.StatType))
            {
                return false;
            }

            modDict[statValue.StatType].Add(statValue);
            modDict[statValue.StatType].Sort(CompareModifierOrder);

            TryUpdateStat(statValue.StatType);

            return true;
        }

        public virtual bool RemoveStatValue(T statValue)
        {

            if (modDict.ContainsKey(statValue.StatType)
                && modDict[statValue.StatType].Remove(statValue))
            {

                TryUpdateStat(statValue.StatType);
                return true;
            }

            else return false;
        }

        public virtual bool TryGetValue(E stat, out float value)
        {
            if (valueDict.TryGetValue(stat, out value))
            {
                return true;
            }

            else return false; // Key not found
        }

        public virtual bool TryUpdateStat(E statType)
        {
            if (!modDict.ContainsKey(statType))
            {
                return false;
            }

            List<T> valueModifiers = modDict[statType];

            float finalValue = 0;
            float sumPercentAdd = 0;
            for (int i = 0; i < valueModifiers.Count; i++)
            {
                StatValue<E> mod = valueModifiers[i];

                if (mod.StatValueType == StatValueType.Flat)
                {
                    finalValue += (mod.Value);
                }
                else if (mod.StatValueType == StatValueType.PercentAccumulate)
                {
                    sumPercentAdd += (mod.Value);

                    if (i + 1 >= valueModifiers.Count
                        || valueModifiers[i + 1].StatValueType != StatValueType.PercentAccumulate)
                    {
                        finalValue *= 1 + sumPercentAdd;
                        sumPercentAdd = 0;
                    }
                }
                else if (mod.StatValueType == StatValueType.PercentMulti)
                {
                    finalValue *= (1 + mod.Value);
                }
            }

            valueDict[statType] = (float)Math.Round(finalValue, 4);

            return true;
        }

        protected virtual int CompareModifierOrder(T a, T b)
        {
            if (a.StatValueType < b.StatValueType)
            {
                return -1;
            }
            else if (a.StatValueType > b.StatValueType)
            {
                return 1;
            }
            return 0;
        }
    }

}