using Entities;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : StaticInstance<EnemyManager>
{
    [SerializeField, Header("Enemy Pooling")] List<EnemySO> EnemySOList;
    [SerializeField] int initalPoolSize = 25;
    [SerializeField] int poolExtension = 25;

    [SerializeField, Header("Testing")] EnemySO testEnemySO;
    [SerializeField, Range(5, 18), ] float maxSpawnDistance;
    [SerializeField] bool autoSpawn = true;
    [SerializeField, Range(1, 20)] float spawnTime = 1;
    [ReadOnly] float timeToNextSpawn = 1;
    [SerializeField, ReadOnly] int currentActive = 0;
    private List<Enemy> activeEnemies = new();

    private Dictionary<EnemySO, Queue<Enemy>> enemySystemPools = new();

    private void Start()
    {
        foreach (EnemySO enemySO in EnemySOList)
        {
            CreateNewEnemyPool(enemySO);
        }

        CreateNewEnemyPool(testEnemySO);
    }

    private void CreateNewEnemyPool(EnemySO enemySO)
    {
        enemySystemPools.Add(enemySO, new());
        ExtendEnemyPool(enemySO, initalPoolSize);
    }

    private void ExtendEnemyPool(EnemySO enemySO, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Enemy enemy = Instantiate(enemySO.EnemyPrefab, Vector3.zero, Quaternion.identity, transform);
            enemy.EnemySOTest = null;
            enemy.gameObject.SetActive(false);
            enemySystemPools[enemySO].Enqueue(enemy);
        }
    }

    public Enemy RequestEnemy(EnemySO enemySO, Vector3 pos, Quaternion rot)
    {
        if (!enemySystemPools.ContainsKey(enemySO))
        {
            CreateNewEnemyPool(enemySO);
        }

        if (!enemySystemPools[enemySO].TryDequeue(out Enemy enemy))
        {
            ExtendEnemyPool(enemySO, poolExtension);
            enemy = enemySystemPools[enemySO].Dequeue();
        }


        enemy.transform.SetPositionAndRotation(pos, rot);
        enemy.AssignEnemy(enemySO);
        enemy.GameObject.SetActive(true);
        activeEnemies.Add(enemy);
        currentActive++;


        return enemy;
    }


    public void ReturnEnemyToPool(Enemy enemy)
    {
        if (!enemySystemPools.ContainsKey(enemy.EnemySO))
        {
            return;
        }


        enemy.gameObject.SetActive(false);
        enemySystemPools[enemy.EnemySO].Enqueue(enemy);
        activeEnemies.Remove(enemy);
        currentActive--;
    }

    public void UpdateActiveEnemyModifiedStats()
    {
        foreach(Enemy enemy in activeEnemies)
        {
            enemy.UpdateEntityStats();
        }
    }

    void Update()
    {
        if (!autoSpawn || testEnemySO == null) return;

        timeToNextSpawn -= Time.deltaTime;


        if (timeToNextSpawn <= 0f)
        {

            timeToNextSpawn = spawnTime;

            SpawnEnemyTest();
        }
    }

    [Button(enabledMode: EButtonEnableMode.Playmode)]
    private void SpawnEnemyTest()
    {
        if (testEnemySO == null) return;

        var rangeX = Random.Range(-maxSpawnDistance, maxSpawnDistance);
        var rangeZ = Random.Range(-maxSpawnDistance, maxSpawnDistance);

        Enemy enemy = RequestEnemy(testEnemySO, new Vector3(rangeX, 0.1f, rangeZ), Quaternion.identity);
        enemy.Transform.LookAt(Camera.main.transform);
    }
}
