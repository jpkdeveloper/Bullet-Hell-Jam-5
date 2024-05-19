using Abilities;
using Audio;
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

        [field: SerializeField] public List<BossSO> AvailableBosses { get; private set; }
        [field: SerializeField] public BossNode[] NodeLocations { get; private set; }
        public Boss CurrentBoss { get; private set; }
        public bool IsActive { get; private set; } = false;
        private List<Coroutine> currentAbilityCoroutines = new List<Coroutine>(500);

        public bool ActivateBoss(Boss boss)
        {
            if (IsActive || boss == null) return false;

            CurrentBoss = boss;
            BossSO bossSO = boss.BossSO;

            ClearCurrentCoroutines();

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

            AudioManager.Instance.ChangeBGMusicState(BGMusic.Boss);

            return true;
        }

        public bool DeactivateBoss()
        {
            if (!IsActive || CurrentBoss == null) return false;

            ClearCurrentCoroutines();

            if (AvailableBosses.Count != 0)
            {
                AvailableBosses.Remove(CurrentBoss.BossSO);
            }

            CurrentBoss.gameObject.SetActive(false);
            CurrentBoss = null;
            IsActive = false;

            //Maybe a better clean up method
            Destroy(CurrentBoss);

            AudioManager.Instance.ChangeBGMusicState(BGMusic.Game);

            return true;
        }

        public void ClearCurrentCoroutines()
        {
            foreach (Coroutine coroutine in currentAbilityCoroutines)
            {
                if (coroutine != null)
                    AbilityInitializer.Instance.StopCoroutine(coroutine);
            }

            currentAbilityCoroutines.Clear();
        }

        public bool ExecuteAbilitySequence(AbilityPrimarySO abilitySO, Vector3 pos)
        {
            if (!IsActive || CurrentBoss == null) return false;

            if(CurrentBoss.TryCastBossAbility(abilitySO, pos, out Coroutine bossAbilityRoutine))
            {
                currentAbilityCoroutines.Add(bossAbilityRoutine);
            }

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
        public Boss GetNextBoss()
        {
            if (AvailableBosses.Count != 0 && !IsActive)
            {
                Boss boss = Instantiate(AvailableBosses[0].BossPrefab, Vector3.zero, Quaternion.identity, transform);
                boss.AssignBoss(AvailableBosses[0]);
                boss.gameObject.SetActive(true);

                ActivateBoss(boss);

                return boss;
            }

            return null;
        }
    }
}