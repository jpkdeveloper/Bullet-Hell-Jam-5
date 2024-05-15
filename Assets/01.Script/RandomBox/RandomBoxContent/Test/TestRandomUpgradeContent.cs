using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class TestRandomUpgradeContent : RandomBoxContent
{
    [SerializeField] GameObject Reword;
    [SerializeField] Transform RewordPos;

    public override void OnRandomBoxAccept(bool isSuccess)
    {
        if (isSuccess)
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Get a upgrade");
            Instantiate(Reword, RewordPos.position, Reword.transform.rotation);
        }
        else
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Not getting a upgrade");
        }

        base.OnRandomBoxAccept(isSuccess);
    }

    public override void OnRandomBoxRefuse()
    {

        base.OnRandomBoxRefuse();
    }
}
