using Abilities;
using Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{
    public enum BossTargeting
    {
        Player,

        Node1,
        Node2,
        Node3,
        Node4,
        Node5,
        Node6,
        Node7,
        Node8,
        Node9,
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

    [Serializable]
    public class BossNodeData
    {
        [field: SerializeField] public float TotalDuration { get; private set; } = 0;
        [field: SerializeField] public List<AbilitySequence> AbilitySequences { get; private set; }
    }

    [CreateAssetMenu(menuName = "Entity/BossSO")]
    public class BossSO : EntitySO
    {
        [field: SerializeField, Header("Prefab")] public Boss BossPrefab { get; private set; }

        [field: Header("Boss Node Behavioral Data")]
        [field: SerializeField] public BossNodeData Node_1 { get; private set; }
        [field: SerializeField] public BossNodeData Node_2 { get; private set; }
        [field: SerializeField] public BossNodeData Node_3 { get; private set; }
        [field: SerializeField] public BossNodeData Node_4 { get; private set; }
        [field: SerializeField] public BossNodeData Node_5 { get; private set; }
        [field: SerializeField] public BossNodeData Node_6 { get; private set; }
        [field: SerializeField] public BossNodeData Node_7 { get; private set; }
        [field: SerializeField] public BossNodeData Node_8 { get; private set; }
        [field: SerializeField] public BossNodeData Node_9 { get; private set; }
    }

}