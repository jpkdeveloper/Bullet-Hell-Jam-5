using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class LevelDoorContent : RandomBoxContent//Level door is part of random box system
{
    [SerializeField] Transform movePos;

    [Space(10f)]
    [SerializeField] GameObject closedObj;
    [SerializeField] GameObject openObj;

    Transform player;

    public LevelManager LevelManager { get; set; }

    protected override void Init()
    {
        base.Init();

        player = GameObject.FindWithTag("Player").transform;

        //Debug.Log(LevelManager);

        //if (isUsed) CloseDoor();
        //else OpenDoor();
    }

    protected override void EndContent()
    {
        CloseDoor();
    }

    void UseDoor()
    {
        Debug.Log("Move to next level");
        player.GetComponent<Rigidbody>().MovePosition(movePos.position);

        if (LevelManager) LevelManager.StartNextLevel();
    }

    public override void OnRandomBoxAccept(bool isWin)
    {
        base.OnRandomBoxAccept(isWin);

        if (isWin)
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Hmm.. something is wrong");
            player.transform.position = movePos.position;
        }
        else
        {
            RandomBoxManager.Instance.ChangeEndDescribeUI("Survive in the room");
            
            UseDoor();
        }
    }

    public override void OnRandomBoxRefuse()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

        base.OnRandomBoxRefuse();
    }

    public void OpenDoor()
    {
        //Debug.Log("Open Door");

        isUsed = false;
        openObj.SetActive(true);
        closedObj.SetActive(false);
    }

    public void CloseDoor()
    {
        //Debug.Log("Close Door");

        isUsed = true;
        openObj.SetActive(false);
        closedObj.SetActive(true);
    }
}
