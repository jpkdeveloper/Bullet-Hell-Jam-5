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

        public Boss CurrentBoss { get; set; }
        public BossNodeData BossNodeData { get; private set; }
        public bool IsActive { get; private set; } = false;

        private float bossNodeDuration = 0f;
        private float bossNodeTimeElapsed = 0f;

        private List<CurrentSequenceData> currentSequences = new(10);

        public void InsertBossNodeData(BossNodeData bossNodeData)
        {
            if (IsActive) { return; }

            BossNodeData = bossNodeData;
        }

        public void DeactiveBossNode()
        {
            IsActive = false;
            BossNodeData = null;
            BossManager.Instance.ChangeBossNode();
        }

        public void ExecuteBossNodeData()
        {
            if (IsActive || BossNodeData == null) { return; }
            currentSequences.Clear();

            bossNodeDuration = BossNodeData.TotalDuration;
            bossNodeTimeElapsed = 0;

            foreach (AbilitySequence abilitySequence in BossNodeData.AbilitySequences)
            {
                CurrentSequenceData currentSequenceData = new(abilitySequence)
                {
                    CooldownTimeRemaining = abilitySequence.StartDelay
                };

                currentSequences.Add(currentSequenceData);

            }

            IsActive = true;
        }

        public bool SequenceCompleted()
        {
            return bossNodeTimeElapsed >= bossNodeDuration;
        }

        private void ExecuteSequenceAbility(CurrentSequenceData sequenceData, Vector3 pos)
        {
            CurrentBoss.UseBossAbility(sequenceData.Sequence.AbilityPrimarySO, pos);
        }


        public void Update()
        {
            if (!IsActive) return;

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

                    ExecuteSequenceAbility(currentSequenceData, targetPos);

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