using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestRandomBoxContent : RandomBoxContent
{
    [SerializeField] Transform winPos;
    [SerializeField] Transform losePos;

    Transform player;

    protected override void Init()
    {
        base.Init();

        player = GameObject.FindWithTag("Player").transform;
    }

    public override void OnRandomBoxAccept(bool isWin)
    {
        if (isWin)
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Down");
            player.transform.position = winPos.position;
        }
        else
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Survive in the room");
            player.transform.position = losePos.position;
        }
            

        base.OnRandomBoxAccept(isWin);
    }

    public override void OnRandomBoxRefuse()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

        base.OnRandomBoxRefuse();
    }
}
