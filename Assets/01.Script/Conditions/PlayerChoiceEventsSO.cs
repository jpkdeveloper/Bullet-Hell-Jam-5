using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Conditions
{
    [CreateAssetMenu(menuName = "PlayerChoiceEventSO")]
    public class PlayerChoiceEventsSO : MonoBehaviour
    {
        [field: SerializeField] public string Description;
        [field: SerializeField] public List<StatUpgrade> StatUpgrades;
    }
}