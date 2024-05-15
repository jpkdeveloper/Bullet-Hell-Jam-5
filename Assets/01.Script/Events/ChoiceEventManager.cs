using Events;
using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Events
{
    public enum ChoiceOutcome
    {
        Success,
        Failure
    }

    //I already made choiceManager(which is RandomBoxManager) so I'll use this as Stat Choice Manager( - Jae)
    public class ChoiceEventManager : MonoBehaviour
    {
        public class ChoiceEventWrapper
        {
            public ChoiceEventSO ChoiceEventSO { get; private set; }
            public ChoiceOutcome ChoiceOutcome { get; private set; }

            public ChoiceEventWrapper(ChoiceEventSO choiceEventSO , ChoiceOutcome choiceOutcome)
            {
                ChoiceEventSO = choiceEventSO;
                ChoiceOutcome = choiceOutcome;
            }
        }

        [field: SerializeField] List<ChoiceEventSO> choiceEvents;

        readonly HashSet<ChoiceEventSO> availableChoiceEvents = new();
        readonly List<ChoiceEventWrapper> acquiredChoiceEvents = new();

        private void Start()
        {
            foreach (ChoiceEventSO choiceEvent in choiceEvents)
            {
                availableChoiceEvents.Add(choiceEvent);
            }
        }

        //Finding this Function in this class with using "StatChoiceManager" tags (- Jae)
        public void SelectChoiceEvent(ChoiceEventSO choiceEvent, bool isSuccess)
        {
            //choose Success outcome int the RandomBoxManager

            if (availableChoiceEvents.Contains(choiceEvent))
            {
                //float randomChance = Random.Range(0f, 100f);
                ChoiceOutcome choiceOutcome;

                //randomChance < choiceEvent.SuccessChance
                if (isSuccess)
                {
                    choiceOutcome = ChoiceOutcome.Success;
                }

                else choiceOutcome = ChoiceOutcome.Failure;

                ChoiceEventWrapper choiceWrapper = new(choiceEvent, choiceOutcome);

                acquiredChoiceEvents.Add(choiceWrapper);

                ExecuteChoiceEvent(choiceWrapper);
            }

        }

        private void ExecuteChoiceEvent(ChoiceEventWrapper choiceEventWrapper)
        {
            var EntityMods = EntityModifications.Instance;

            if(choiceEventWrapper.ChoiceOutcome == ChoiceOutcome.Success)
            {
                foreach(StatModifier upgrade in choiceEventWrapper.ChoiceEventSO.SuccessStats)
                {
                    EntityMods.InsertStatModifier(upgrade);
                }
            }

            else //failure
            {
                foreach (StatModifier upgrade in choiceEventWrapper.ChoiceEventSO.FailureStats)
                {
                    EntityMods.InsertStatModifier(upgrade);
                }
            }
        }
    }
}
