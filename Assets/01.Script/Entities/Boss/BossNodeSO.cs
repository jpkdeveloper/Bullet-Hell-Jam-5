using Abilities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{
    public enum BossTargeting
    {
        Player,
        Center,
    }

    [Serializable]
    public class AbilitySequence
    {
        [field: SerializeField] public AbilityPrimarySO AbilityPrimarySO { get; private set; }
        [field: SerializeField] public BossTargeting BossTargeting { get; private set; }
        [field: SerializeField] public float StartDelay { get; private set; } = 1f;
        [field: SerializeField] public bool HasLoop { get; private set; } = false;
        [field: SerializeField, Range(0f, 120)] public float LoopDelay { get; private set; } = 1;
    }

    [CreateAssetMenu(menuName = "Entity/Utility/BossNodeSO")]
    public class BossNodeSO : ScriptableObject
    {
        [field: SerializeField] public float TotalDuration { get; private set; } = 0;
        [field: SerializeField] public List<AbilitySequence> AbilitySequences { get; private set; }
    }
}