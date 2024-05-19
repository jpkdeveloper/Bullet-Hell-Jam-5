using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelContent : MonoBehaviour//Each level content
{
    [SerializeField] Transform levelObjects;

    [SerializeField] List<Transform> levelWaveObjects;

    [Space(10f)]
    [SerializeField] Transform rewardPos;
    public Transform RewardPos { get => rewardPos; }
    
    int currentWave = 0;//CurrentWave
    int currentEnemyNum;

    LevelManager levelManager;

    // Start is called before the first frame update
    void Start()
    {

    }

    public void StartLevel(LevelManager levelManager)
    {
        levelObjects.gameObject.SetActive(true);

        this.levelManager = levelManager;

        this.gameObject.SetActive(true);//Turn on the level Object

        if (levelWaveObjects.Count == 0)
        {
            ClearLevel();//If there are no waves clear the level
            return;
        }

        //foreach(Transform wave in levelWaveObjects) wave.gameObject.SetActive(false);//Turn off all waves

        StartCoroutine(DelayWave());
    }

    IEnumerator DelayWave()
    {
        levelManager.CountDownObj.Restart();

        yield return new WaitUntil(() => levelManager.CountDownObj.gameObject.activeSelf == false);

        currentWave = 0;
        StartCurrentWave();
    }

    void ClearLevel()//When waves are finished
    {
        if(RewardPos) levelManager.CreateReward(rewardPos.position);

        levelManager.OpenLevelDoor();//Open the next level door

        this.enabled = false;//Turn off level content script
    }

    public void EndLevel()//When going to next level
    {
        levelObjects.gameObject.SetActive(false);

        this.gameObject.SetActive(false);
    }

    #region Wave Setting
    public void ResisterSpawnEnemy(Enemy enemy)//Coll this when create the enemy to Resister into this level
    {
        currentEnemyNum++;
        enemy.OnEntityDestroyed.AddListener(OnEnemyDestroyed);
    }

    public void ResisterSpawnEnemy(Boss boss)
    {
        currentEnemyNum++;
        boss.OnEntityDestroyed.AddListener(OnEnemyDestroyed);
    }

    public void OnEnemyDestroyed()
    {
        currentEnemyNum--;

        //Start next wave when all enemies are destroyed
        if(currentEnemyNum == 0)
        {
            StartNextLevel();
        }
    }

    void StartCurrentWave()
    {
        //If it was final wave finish the level
        if(currentWave >= levelWaveObjects.Count)
        {
            ClearLevel();
            return;
        }

        //Spawn every enemy on wave
        SpawnContent[] spawners = levelWaveObjects[currentWave].GetComponentsInChildren<SpawnContent>();
        foreach (SpawnContent spawner in spawners) spawner.CreateEnemy(this);

        if(currentEnemyNum == 0)
        {
            Debug.LogError("There are no enemies on current Wave");
            StartNextLevel();
        }
    }

    void StartNextLevel()
    {
        currentWave++;
        StartCurrentWave();
    }

    #endregion Wave Setting
    
}
