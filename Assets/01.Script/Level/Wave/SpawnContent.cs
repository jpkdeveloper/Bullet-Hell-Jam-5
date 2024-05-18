using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnContent : MonoBehaviour
{

    public virtual void CreateEnemy(LevelContent levelContent)
    {
        BossManager.Instance.GetNextBoss();
    }
}
