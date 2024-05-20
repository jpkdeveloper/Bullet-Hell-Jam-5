using Audio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameClearUI : MonoBehaviour
{
    [SerializeField] float timeSlowDuration = 2f;
    float _time;

    [SerializeField] GameObject uiObject;

    private void Awake()
    {
        uiObject.SetActive(false);

        GameManager.Instance.OnGameClear.AddListener(OnGameClear);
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

    public void OnGameClear()
    {
        uiObject.SetActive(true);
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
