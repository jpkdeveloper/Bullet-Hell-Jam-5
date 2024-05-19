using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Weapons;
using static UnityEditor.Progress;

public class RandomWeaponContent : RandomBoxContent
{
    [Space(10f)]
    [SerializeField] string successUI;
    [SerializeField] string failureUI;

    [Space(15f)]
    [SerializeField] List<WeaponPrimarySO> weaponDatas;
    WeaponPrimarySO weapon;

    [Space(15f)]
    [SerializeField] Transform weaponPos;
    [SerializeField] float weaponScaleMultiplier = 2f;

    Player player;

    protected override void Init()
    {
        weapon = weaponDatas[Random.Range(0, weaponDatas.Count)];

        Transform weaponTr = Instantiate(weapon.WeaponMeodelPrefab, weaponPos.position, weapon.WeaponMeodelPrefab.transform.rotation).transform;
        weaponTr.transform.parent = weaponPos;
        weaponTr.localScale *= weaponScaleMultiplier;

        player = GameObject.FindWithTag("Player").GetComponent<Player>();

        LevelManager.Instance.AddAditionalObj(this.gameObject);

        base.Init();
    }

    public override void OnRandomBoxAccept(bool isSuccess)
    {
        //Change Weapon when Success
        if (isSuccess)
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI( "Success : " + successUI);
            player.ChangeWeapon(weapon);
        }
        else//Damage player when failed
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Failure : " + failureUI);
            player.CurrentHealth -= 1;
        }

        base.OnRandomBoxAccept(isSuccess);
    }
}
