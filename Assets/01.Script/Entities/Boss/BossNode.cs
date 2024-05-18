using Abilities;
using Entities;
using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Entities
{
    public class BossNode : MonoBehaviour
    {
        private class CurrentSequenceData
        {
            public AbilitySequence Sequence { get; }
            public float CooldownTimeRemaining { get; set; }
            public bool IsActive { get; set; } 

            public CurrentSequenceData(AbilitySequence sequence)
            {
                Sequence = sequence;
                CooldownTimeRemaining = 0;
                IsActive = true;
            }
        }

        public BossNodeSO BossNodeSO { get; private set; }

        private float bossNodeDuration = 0f;
        private float bossNodeTimeElapsed = 0f;

        private List<CurrentSequenceData> currentSequences = new(10);

        public void InsertBossNodeData(BossNodeSO bossNodeSO)
        {
            if (gameObject.activeInHierarchy) { return; }

            BossNodeSO = bossNodeSO;
        }

        public void DeactiveBossNode()
        {
            gameObject.SetActive(false);
            BossManager.Instance.ClearCurrentCoroutines();
        }

        public void ExecuteBossNodeSequence()
        {
            if (gameObject.activeInHierarchy || BossNodeSO == null) { return; }
            currentSequences.Clear();

            bossNodeDuration = BossNodeSO.TotalDuration;
            bossNodeTimeElapsed = 0;

            foreach (AbilitySequence abilitySequence in BossNodeSO.AbilitySequences)
            {
                CurrentSequenceData currentSequenceData = new(abilitySequence)
                {
                    CooldownTimeRemaining = abilitySequence.StartDelay
                };

                currentSequences.Add(currentSequenceData);

            }

            gameObject.SetActive(true);
        }

        public bool SequenceCompleted()
        {
            return bossNodeTimeElapsed >= bossNodeDuration;
        }

        private void AbilitySequenceCallback(CurrentSequenceData sequenceData, Vector3 pos)
        {
            BossManager.Instance.ExecuteAbilitySequence(sequenceData.Sequence.AbilityPrimarySO, pos);
        }


        public void Update()
        {
            if (!gameObject.activeInHierarchy) return;

            if(!BossManager.Instance.IsActive)
            {
                DeactiveBossNode();
                return;
            }

            bossNodeTimeElapsed += Time.deltaTime;

            if (bossNodeTimeElapsed > bossNodeDuration)
            {
                DeactiveBossNode();
                return;
            }

            foreach(CurrentSequenceData currentSequenceData in currentSequences)
            {
                currentSequenceData.CooldownTimeRemaining -= Time.deltaTime;

                if(currentSequenceData.CooldownTimeRemaining <= 0
                    && currentSequenceData.IsActive)
                {
                    Vector3 targetPos =
                        BossManager.Instance.GetBossTargetPosition(currentSequenceData.Sequence.BossTargeting);

                    AbilitySequenceCallback(currentSequenceData, targetPos);

                    if(currentSequenceData.Sequence.HasLoop)
                    {
                        currentSequenceData.CooldownTimeRemaining 
                            = currentSequenceData.Sequence.LoopDelay;
                    }

                    else
                    {
                        currentSequenceData.IsActive = false;
                    }
                }
            }
        }


    }
}