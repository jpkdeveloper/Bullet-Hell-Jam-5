using Audio;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUI : MonoBehaviour
{
    public List<TMP_Text> textToFade;

    public float fadeInDuration = 0.5f;
    public float fadeOutDuration = 0.5f;
    public float fadeWaitDuration = 0.5f;
    [Range(0, 1)] public float minFade = 0.3f;

    private List<(TMP_Text, Color)> textRefs = new(10);

    [SerializeField] GameObject currentUI;

    // Start is called before the first frame update
    void Start()
    {
        foreach(TMP_Text text in textToFade)
        {
            textRefs.Add((text, text.color));
            text.color = Color.clear;
        }

        StartCoroutine(FadeText());
    }

    public void PlayGame()
   {
        SceneManager.LoadScene("MAIN");
        AudioManager.Instance.ChangeBGMusicState(BGMusic.Game);
   }

    public void HowToPlay()
    {

    }

    public void Setting()
    {

    }

    IEnumerator FadeText()
    {

        while (true)
        {

            float elapsedTime = 0f;
            while (elapsedTime < fadeInDuration)
            {
                elapsedTime += Time.deltaTime;
                foreach (var kvp in textRefs)
                {
                    float t = Mathf.Clamp01(elapsedTime / fadeInDuration);
                    kvp.Item1.color = Color.Lerp(new Color(kvp.Item2.r, kvp.Item2.g, kvp.Item2.b, minFade), kvp.Item2, t);
                }
                yield return null;
            }

            yield return new WaitForSeconds(fadeWaitDuration);

            elapsedTime = 0f;
            while (elapsedTime < fadeOutDuration)
            {
                elapsedTime += Time.deltaTime;
                foreach (var kvp in textRefs)
                {
                    float t = Mathf.Clamp01(elapsedTime / fadeOutDuration);
                    kvp.Item1.color = Color.Lerp(kvp.Item2, new Color(kvp.Item2.r, kvp.Item2.g, kvp.Item2.b, minFade), t);
                }
                yield return null;
            }

            yield return new WaitForSeconds(fadeWaitDuration);
        }
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ChangeUI(GameObject ui)
    {
        currentUI.SetActive(false);

        currentUI = ui;

        currentUI.SetActive(true);
    }
}
