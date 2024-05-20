using Abilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    //Making it to SingleTon
    private static LevelManager instance;
    public static LevelManager Instance { get { return instance; } }

    [SerializeField] List<LevelContent> levels;

    int currentLevel = 0;

    public LevelContent CurrentLevel { get => levels[currentLevel]; }

    public int CurrentLevelNum {  get { return currentLevel; } }
    public bool IsFinalLevel { get => currentLevel == levels.Count - 1; }

    [Space(10f)]
    [SerializeField] GifScript countDownObj;
    public GifScript CountDownObj { get { return countDownObj; } }

    [Space(10f)]
    [SerializeField] LevelDoorContent levelDoor;

    List<GameObject> additionalObj = new List<GameObject>();


    [Space(10f)]
    [SerializeField] List<GameObject> RewardObjs = new List<GameObject>();

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(this.gameObject);

        if (levels.Count == 0)//If there is no levels, just destroy
        {
            Destroy(gameObject);
            return;
        }

        levelDoor.LevelManager = this;

        foreach (LevelContent level in levels) level.gameObject.SetActive(false);//Turn off all Levels

        levels[currentLevel].StartLevel(this);


    }

    public void CreateReward(Vector3 pos)
    {
        pos.y = 0;

        Instantiate(RewardObjs[Random.Range(0, RewardObjs.Count)], pos, Quaternion.identity);
    }

    public void StartNextLevel()
    {
        Debug.Log("Level " + (currentLevel + 1) + " Start");
        AbilityInitializer.Instance.ReturnAllAbilityObjects();

        levels[currentLevel].EndLevel();

        currentLevel++;

        levels[currentLevel].StartLevel(this);

        int count = additionalObj.Count;
        for (int i=0; i < count; i++)
        {
            Destroy(additionalObj[i]);
        }

        additionalObj.Clear();
    }

    public void OpenLevelDoor()
    {
        if (IsFinalLevel) return;//Don't open when it's final Level

        levelDoor.OpenDoor();

        
    }

    public void AddAditionalObj(GameObject obj)
    {
        additionalObj.Add(obj);
    }
}
