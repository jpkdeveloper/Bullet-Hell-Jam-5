using Modifications;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntitySO : ScriptableObject
{
    public const float MaxMovementSpeed = 30f;

    [field: SerializeField, Range(1, 1000), Header("Base Stats")] public int DefaultHealth { private set; get; } = 1;
    [field: SerializeField, Range(1, 100)] public int DefaultMovementSpeed { private set; get; } = 1;

    //[field: SerializeField, Range(0, 5), Header("Entity Upgrades")] public int HealthUpgrade { private set; get; } = 0;
    //[field: SerializeField, Range(0, 5)] public int MovementSpeedUpgrade { private set; get; } = 0;
    //[field: SerializeField, Range(0, 5)] public int DamageUpgrade { private set; get; } = 0;
    //[field: SerializeField, Range(0, 5)] public int FireSpeedUpgrade { private set; get; } = 0;
    //[field: SerializeField, Range(0, 5)] public int ProjectileSpeedUpgrade { private set; get; } = 0;
    //[field: SerializeField, Range(0, 5)] public int ProjectileSizeUpgrade { private set; get; } = 0;
}
