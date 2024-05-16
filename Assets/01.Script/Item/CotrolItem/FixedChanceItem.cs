using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FixedChanceItem", menuName = "Item/Control Item/Fixed Chance")]
public class FixedChanceItem : ControlItem
{
    public override void ActivateItem()//Fixed Chance to 100% or 0%
    {
        float defaultChance = RandomBoxManager.Instance.SuccessPercentage;

        defaultChance = Random.Range(0f, 100f) < defaultChance ? 100f : 0f;

        RandomBoxManager.Instance.ChangeToSuccessPercentage(defaultChance);
    }
}
