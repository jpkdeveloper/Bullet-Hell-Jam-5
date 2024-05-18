using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawnContent : SpawnContent
{
    public override void CreateEnemy(LevelContent levelContent)
    {
        Boss boss = BossManager.Instance.GetNextBoss();

        levelContent.ResisterSpawnEnemy(boss);
    }
}
