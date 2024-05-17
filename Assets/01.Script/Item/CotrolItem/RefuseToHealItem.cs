using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Entities;

[CreateAssetMenu(fileName = "RefuseToHealItem", menuName = "Item/Control Item/Refuse To Heal")]
public class RefuseToHealItem : ControlItem//Heal when refuse the choice
{
    [SerializeField] int healAmount = 1;

    [SerializeField] string refuseUI;

    public override void ActivateItem()//Fixed Chance to 100% or 0%
    {
        RandomBoxManager.Instance.OnRefuseRandomBox.AddListener(Heal);//Add heal func to refuse event
    }

    void Heal()
    {
        Debug.Log("heal item used");

        Player player = GameObject.FindWithTag("Player").GetComponent<Player>();

        RandomBoxManager.Instance.ChangeEndDescribeUI(refuseUI);

        player.CurrentHealth += healAmount;
    }
}
