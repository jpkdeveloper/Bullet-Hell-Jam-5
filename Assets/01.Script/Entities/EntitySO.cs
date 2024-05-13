using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntitySO : ScriptableObject
{
    public const float MaxMovementSpeed = 30f;

    [field: SerializeField, Range(1f, 1000)] public float MaxHealth { private set; get; } = 1;
    [field: SerializeField, Range(0.1f, 25)] public float MovementSpeed { private set; get; } = 1;

    public Stats<EntityStatType, StatValue<EntityStatType>> GetBaseStats()
    {
        Stats<EntityStatType, StatValue<EntityStatType>> statsList = new();

        statsList.TryAddStatType(EntityStatType.MaxHealth);
        statsList.TryAddStatType(EntityStatType.MovementSpeed);


        statsList.AddStatValue(
            new(EntityStatType.MaxHealth, StatValueType.Flat, MaxHealth));

        statsList.AddStatValue(
            new(EntityStatType.MovementSpeed, StatValueType.Flat, MovementSpeed));

        return statsList;

    }
}
