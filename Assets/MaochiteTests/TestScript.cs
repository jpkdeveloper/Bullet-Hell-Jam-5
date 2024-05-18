using Abilities;
using Entities;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    public Entity<PlayerSO> entity;
    public Transform target;
    public AbilitySO abilitySO;
    private Ability Ability;

    private void Start()
    {
        Ability = new AbilityPrimary(abilitySO, null);
    }

    [Button(enabledMode: EButtonEnableMode.Playmode)]
    private void FireAbility() 
    {
        Ability.TryCast(target.position, out _);
    }
}
