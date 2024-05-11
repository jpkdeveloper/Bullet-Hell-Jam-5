using Stats;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IDamagable
{
    public float CurrentHealth { get; set; }
}

public interface IEntity : IDamagable
{
    public Guid TargetID { get; }
    public bool IsActive { get; }
    public GameObject GameObject { get; }
    public Transform Transform { get; }
    public Stats<EntityStatType, StatValue<EntityStatType>> EntityStats { get; }
    public Stats<AbilityStatType, StatValue<AbilityStatType>> AbilityStats { get; }
}

