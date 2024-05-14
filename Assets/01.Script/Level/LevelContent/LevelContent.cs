using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelContent : MonoBehaviour//Each level content
{
    [SerializeField] Transform levelObjects;

    [SerializeField] List<Transform> levelWaveObjects;

    LevelManager levelManager;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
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
        foreach(Transform wave in levelWaveObjects) wave.gameObject.SetActive(false);//Turn off all waves
    }

    void ClearLevel()
    {
        levelManager.OpenLevelDoor();//Open the next level door

        this.enabled = false;//Turn off level content script
    }

    public void EndLevel()
    {
        levelObjects.gameObject.SetActive(false);

        this.gameObject.SetActive(false);
    }
}
