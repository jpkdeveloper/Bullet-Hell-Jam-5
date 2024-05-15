using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Particles
{
    [CreateAssetMenu(menuName = "ParticleSO")]
    public class ParticleSO : ScriptableObject
    {
        [field: SerializeField] public ParticleSystem ParticleSystemPrefab { get; private set; }
    }
}