using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ParticleSO")]
public class ParticleSO : ScriptableObject
{
    [field: SerializeField] public ParticleSystem ParticleSystemPrefab { get; private set;}
}
