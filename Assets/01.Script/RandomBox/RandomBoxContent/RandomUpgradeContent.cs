using Entities;
using Events;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomUpgradeContent : RandomBoxContent
{
    [Header("Using data not in this Component but in UpgradeContent")]
    [SerializeField] List<ChoiceEventSO> upgradeContents;
    ChoiceEventSO upgradeContent;

    public override float DefaultPercentage => upgradeContent.SuccessChance;

    public override string DescribeUI => upgradeContent.ChoiceDescription;

    public string successUI { get => upgradeContent.SuccessDescription; }

    public string failureUI { get => upgradeContent.FailureDescription; }

    ChoiceEventManager statChoiceManager;

    [SerializeField, Header("For Debug")] bool debuging;

    protected override void Init()
    {
#if UNITY_EDITOR
        if(debuging) upgradeContent = upgradeContents[0];
        else upgradeContent = upgradeContents[Random.Range(0, upgradeContents.Count)];
#else
        upgradeContent = upgradeContents[Random.Range(0, upgradeContents.Count)];
#endif

        if (upgradeContent == null)
        {
            Debug.LogError("No content in the UpgradeBox");
            return;
        }

        statChoiceManager = GameObject.FindWithTag("StatChoiceManager").GetComponent<ChoiceEventManager>();
        if (statChoiceManager == null)
        {
            Debug.LogError("No Stat Choice Manager in the scene");
            return;
        }

        LevelManager.Instance.AddAditionalObj(this.gameObject);

        base.Init();
    }

    public override void OnRandomBoxAccept(bool isSuccess)
    {
        //Use StatChoiceManager to Set Upgrade or Downgrade in stats
        statChoiceManager.SelectChoiceEvent(upgradeContent, isSuccess);

        if (isSuccess)
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Success : " + successUI);
        }
        else
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Failure : " + failureUI);
        }

        base.OnRandomBoxAccept(isSuccess);

    }


}
