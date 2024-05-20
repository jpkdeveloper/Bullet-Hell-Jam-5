using Audio;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] float timeSlowDuration = 2f;
    float _time;

    [SerializeField] GameObject uiObject;
    [SerializeField] TMP_Text levelText;

    private void Awake()
    {
        uiObject.SetActive(false);

        GameManager.Instance.OnGameOver.AddListener(OnGameOver);
    }

    // Start is called before the first frame update
    void Start()
    {
        _time = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (uiObject.activeSelf)
        {
            Time.timeScale = Mathf.Lerp(Time.timeScale, 0f, _time / timeSlowDuration);
            if (_time < timeSlowDuration) _time += Time.unscaledDeltaTime;
        }        
    }

    public void OnGameOver()
    {
        uiObject.SetActive(true);
        levelText.text = "Current Level : Level " + LevelManager.Instance.CurrentLevelNum;
    }

    public void GoToMenu()
    {
        ResetManager();

        AudioManager.Instance.ChangeBGMusicState(BGMusic.MainMenu);
        SceneManager.LoadScene("MENU");
    }

    public void Restart()
    {
        ResetManager();

        AudioManager.Instance.ChangeBGMusicState(BGMusic.Game);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }

    void ResetManager()
    {
        Time.timeScale = 1f;
        _time = 0f;
    }
}
