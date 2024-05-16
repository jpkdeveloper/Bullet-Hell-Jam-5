using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IncreaseChanceItem", menuName = "Item/Control Item/IncreaseChance")]
public class IncreaseChanceItem : ControlItem
{
    public override void ActivateItem()//Increase Percentage
    {
        float defaultChance = RandomBoxManager.Instance.SuccessPercentage;

        defaultChance = defaultChance + (100f - defaultChance) * 0.5f;

        RandomBoxManager.Instance.ChangeToSuccessPercentage(defaultChance);
    }
}
