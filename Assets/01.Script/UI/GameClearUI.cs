using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameClearUI : MonoBehaviour
{
    [SerializeField] float timeSlowDuration = 2f;
    float _time;

    private void Awake()
    {
        this.gameObject.SetActive(false);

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
        Time.timeScale = Mathf.Lerp(Time.timeScale, 0f, _time / timeSlowDuration);
        if (_time < timeSlowDuration) _time += Time.unscaledDeltaTime;
    }

    public void OnGameClear()
    {
        this.gameObject.SetActive(true);
    }

    public void GoToMenu()
    {
        ResetManager();

        SceneManager.LoadScene("MENU");
    }

    public void Restart()
    {
        ResetManager();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    void ResetManager()
    {
        Time.timeScale = 1f;
        _time = 0f;
    }
}
