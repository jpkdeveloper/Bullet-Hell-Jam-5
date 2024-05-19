using Audio;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionToMainMenu : MonoBehaviour
{
    public TMP_Text textToFade;
    public float fadeInDuration = 1.0f;
    public float fadeOutDuration = 1.0f;
    public float waitDuration = 1.0f;
    [Range(0, 1)] public float minFade = 0.3f;


    void Start()
    {
        AudioManager.Instance.ChangeBGMusicState(BGMusic.MainMenu);
        StartCoroutine(FadeTextAndChangeScene());
    }


    IEnumerator FadeTextAndChangeScene()
    {
        Color originalColor = textToFade.color;

 
            float elapsedTime = 0f;
            Color newColor = originalColor;

            // Fade in
            while (elapsedTime < fadeInDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / fadeInDuration);
                textToFade.color = Color.Lerp(new(originalColor.r, originalColor.g, originalColor.b, minFade), newColor, t);
                yield return null;
            }

            yield return new WaitForSeconds(waitDuration);

            elapsedTime = 0f;

            // Fade out
            while (elapsedTime < fadeOutDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / fadeOutDuration);
                Color targetColor = Color.Lerp(newColor, new(originalColor.r, originalColor.g, originalColor.b, minFade), t);
                textToFade.color = targetColor;
                yield return null;
            }

        


        SceneManager.LoadScene("MENU");
    }
}
