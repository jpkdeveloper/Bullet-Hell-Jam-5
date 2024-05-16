using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEditor.PlayerSettings;
using static UnityEngine.EventSystems.EventTrigger;
using static UnityEngine.Rendering.DebugUI.Table;

namespace Entities
{

    public class BossManager : StaticInstance<BossManager>
    {
        [Serializable]
        public struct BossNodes
        {
            [field: SerializeField] public BossNode Node_1 { get; private set; }
            [field: SerializeField] public BossNode Node_2 { get; private set; }
            [field: SerializeField] public BossNode Node_3 { get; private set; }
            [field: SerializeField] public BossNode Node_4 { get; private set; }
            [field: SerializeField] public BossNode Node_5 { get; private set; }
            [field: SerializeField] public BossNode Node_6 { get; private set; }
            [field: SerializeField] public BossNode Node_7 { get; private set; }
            [field: SerializeField] public BossNode Node_8 { get; private set; }
            [field: SerializeField] public BossNode Node_9 { get; private set; }
        }

        [field: SerializeField] public List<Boss> AvailableBosses { get; private set; }
        [field: SerializeField] public BossNodes BossNodeLocations { get; private set; }
        public Dictionary<BossTargeting, Vector3> TargetLocations;
        public Boss CurrentBoss { get; private set; }
        private bool IsActive = false;
        public List<BossNode> Nodes { get; private set; }

        [field: Header("Test/Debug")]
        [field: SerializeField] public BossSO TestBossSO { get; private set; }

        private void Start()
        {
            Nodes = new List<BossNode>
            {
                BossNodeLocations.Node_1,
                BossNodeLocations.Node_2,
                BossNodeLocations.Node_3,
                BossNodeLocations.Node_4,
                BossNodeLocations.Node_5,
                BossNodeLocations.Node_6,
                BossNodeLocations.Node_7,
                BossNodeLocations.Node_8,
                BossNodeLocations.Node_9,
            };
        }

        public bool ActivateBoss(Boss boss)
        {
            if (IsActive || boss == null) return false;

            CurrentBoss = boss;
            BossSO bossSO = boss.BossSO;


            //It's a little crude but lessens the need to error check editor mistakes!

            InsertNewBossAbilities(bossSO.Node_1);
            InsertNewBossAbilities(bossSO.Node_2);
            InsertNewBossAbilities(bossSO.Node_3);
            InsertNewBossAbilities(bossSO.Node_4);
            InsertNewBossAbilities(bossSO.Node_5);
            InsertNewBossAbilities(bossSO.Node_6);
            InsertNewBossAbilities(bossSO.Node_7);
            InsertNewBossAbilities(bossSO.Node_8);
            InsertNewBossAbilities(bossSO.Node_9);

            BossNodeLocations.Node_1.InsertBossNodeData(bossSO.Node_1);
            BossNodeLocations.Node_2.InsertBossNodeData(bossSO.Node_2);
            BossNodeLocations.Node_3.InsertBossNodeData(bossSO.Node_3);
            BossNodeLocations.Node_4.InsertBossNodeData(bossSO.Node_4);
            BossNodeLocations.Node_5.InsertBossNodeData(bossSO.Node_5);
            BossNodeLocations.Node_6.InsertBossNodeData(bossSO.Node_6);
            BossNodeLocations.Node_7.InsertBossNodeData(bossSO.Node_7);
            BossNodeLocations.Node_8.InsertBossNodeData(bossSO.Node_8);
            BossNodeLocations.Node_9.InsertBossNodeData(bossSO.Node_9);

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

        private void InsertNewBossAbilities(BossNodeData bossNodeData)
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

            else
            {
                pos = Instance.TargetLocations[targeting];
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

            TargetLocations = new()
            {
                [BossTargeting.Node1] = BossNodeLocations.Node_1.transform.position,
                [BossTargeting.Node2] = BossNodeLocations.Node_2.transform.position,
                [BossTargeting.Node3] = BossNodeLocations.Node_3.transform.position,
                [BossTargeting.Node4] = BossNodeLocations.Node_4.transform.position,
                [BossTargeting.Node5] = BossNodeLocations.Node_5.transform.position,
                [BossTargeting.Node6] = BossNodeLocations.Node_6.transform.position,
                [BossTargeting.Node7] = BossNodeLocations.Node_7.transform.position,
                [BossTargeting.Node8] = BossNodeLocations.Node_8.transform.position,
                [BossTargeting.Node9] = BossNodeLocations.Node_9.transform.position,
            };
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