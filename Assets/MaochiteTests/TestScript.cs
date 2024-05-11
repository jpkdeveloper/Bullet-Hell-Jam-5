using Abilities;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    public Transform position;
    public Transform target;
    public AbilitySO abilitySO;
    private Ability Ability;

    private void Start()
    {
        Ability = new Ability(abilitySO, null);
    }

    [Button(enabledMode: EButtonEnableMode.Playmode)]
    private void FireAbility() 
    {
        Ability.Cast(position, target);
    }
}
