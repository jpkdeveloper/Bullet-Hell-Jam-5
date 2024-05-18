using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnContent : SpawnContent
{
    [SerializeField] EnemySO enemySO;

    [Space(10f)]
    [SerializeField] Transform enemySpawnPos;//Handle anemy spawn position with this transform child

    private void Awake()
    {
        if (enemySpawnPos == null) enemySpawnPos = this.transform;
    }

    public override void CreateEnemy(LevelContent levelContent)
    {
        if (enemySpawnPos == null) enemySpawnPos = this.transform;

        foreach (Transform tr in enemySpawnPos)
        {
            Enemy enemy = EnemyManager.Instance.RequestEnemy(enemySO, tr.position, tr.rotation);

            levelContent.ResisterSpawnEnemy(enemy);
        }
    }
}
