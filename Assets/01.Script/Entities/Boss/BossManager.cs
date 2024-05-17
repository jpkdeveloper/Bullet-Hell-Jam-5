using Abilities;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{

    public class BossManager : StaticInstance<BossManager>
    {
        private const int NUM_NODES = 9;

        [field: SerializeField] public List<Boss> AvailableBosses { get; private set; }
        [field: SerializeField] public BossNode[] NodeLocations { get; private set; }
        public Boss CurrentBoss { get; private set; }
        private bool IsActive = false;
        [field: Header("Test/Debug")]
        [field: SerializeField] public BossSO TestBossSO { get; private set; }

        public bool ActivateBoss(Boss boss)
        {
            if (IsActive || boss == null) return false;

            CurrentBoss = boss;
            BossSO bossSO = boss.BossSO;

            for (int i = 0; i < NUM_NODES; i++)
            {
                NodeLocations[i].InsertBossNodeData(bossSO.NodeDataArray[i]);
            }

            foreach (BossNode node in NodeLocations)
            {
                InsertNewBossAbilities(node.BossNodeSO);
            }

            boss.gameObject.SetActive(true);
            IsActive = true;

            return true;
        }

        public bool ChangeBossNode()
        {
            if (!IsActive || CurrentBoss == null) return false;

            return true;
        }

        public bool DeactivateBoss()
        {
            if (!IsActive || CurrentBoss == null) return false;

            CurrentBoss.gameObject.SetActive(false);
            CurrentBoss = null;
            IsActive = false;

            return true;
        }

        public bool ExecuteAbilitySequence(AbilityPrimarySO abilitySO, Vector3 pos)
        {
            if (!IsActive || CurrentBoss == null) return false;

            CurrentBoss.UseBossAbility(abilitySO, pos);

            return true;
        }

        private void InsertNewBossAbilities(BossNodeSO bossNodeData)
        {
            foreach (AbilitySequence abilitySequence in bossNodeData.AbilitySequences)
            {
                CurrentBoss.InsertEnemyAbility(abilitySequence.AbilityPrimarySO);
            }
        }

        public Vector3 GetBossTargetPosition(BossTargeting targeting)
        {
            Vector3 pos;

            if (targeting == BossTargeting.Player)
            {
                pos = PlayerManager.Instance.Player.transform.position;
            }

            else //BossTargeting.Center
            {
                pos = Vector3.zero;
            }

            return pos;
        }

        protected override void Awake()
        {
            base.Awake();

            foreach (Boss boss in AvailableBosses)
            {
                boss.gameObject.SetActive(false);
            }
        }

        private void OnValidate()
        {
            NodeLocations = GetComponentsInChildren<BossNode>();

            if(NodeLocations.Length != NUM_NODES)
            {
                Debug.LogWarning("Incorrect amount of BossNodes on BossManager");
            }
        }

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        public void ActivateBossTest()
        {
            Boss boss = Instantiate(TestBossSO.BossPrefab, Vector3.zero, Quaternion.identity, transform);
            boss.AssignBoss(TestBossSO);
            boss.gameObject.SetActive(true);

            ActivateBoss(boss);
        }
    }
}