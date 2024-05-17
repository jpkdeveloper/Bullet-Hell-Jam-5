using Abilities;
using Entities;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{
    [CreateAssetMenu(menuName = "Entity/BossSO")]
    public class BossSO : EntitySO
    {
        [field: SerializeField, Header("Prefab")] public Boss BossPrefab { get; private set; }
        [field: SerializeField, HideInInspector] public BossNodeSO[] NodeDataArray { get; private set; }

        [field: Header("Boss Node Behavioral Data")]
        [field: SerializeField, Expandable] public BossNodeSO Node_1 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_2 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_3 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_4 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_5 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_6 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_7 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_8 { get; private set; }
        [field: SerializeField, Expandable] public BossNodeSO Node_9 { get; private set; }

        private void OnValidate()
        {
            NodeDataArray = new[]
            {
                Node_1,
                Node_2,
                Node_3,
                Node_4,
                Node_5,
                Node_6,
                Node_7,
                Node_8,
                Node_9,
            };
        }
    }

}