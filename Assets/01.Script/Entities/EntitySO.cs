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
}
