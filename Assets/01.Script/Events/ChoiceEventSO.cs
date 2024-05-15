using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Events
{

    [CreateAssetMenu(menuName = "ChoiceEventSO")]
    public class ChoiceEventSO : ScriptableObject
    {
        [field: SerializeField] public string ChoiceDescription;
        [field: SerializeField, Range(0, 100)] public float SuccessChance;

        [field: SerializeField] public string SuccessDescription;
        [field: SerializeField] public List<StatModifier> SuccessStats;

        [field: SerializeField] public string FailureDescription;
        [field: SerializeField] public List<StatModifier> FailureStats;
    }
}