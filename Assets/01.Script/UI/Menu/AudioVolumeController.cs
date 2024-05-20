using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Audio
{
    public class AudioVolumeController : MonoBehaviour
    {
        private enum AudioKind
        {
            BGM, SFX
        }

        [SerializeField] AudioKind audioKind;
        Slider volumeSlider;

        // Start is called before the first frame update
        void Start()
        {
            volumeSlider = GetComponent<Slider>();

            if (!AudioManager.Instance) return;

            switch (audioKind)
            {
                case AudioKind.BGM:
                    volumeSlider.value = AudioManager.Instance.BGMVolume;
                    volumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetBGMVolume);              
                    break;
                case AudioKind.SFX:
                    volumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetSFXVolume);
                    volumeSlider.value = AudioManager.Instance.SFXVolume;
                    break;
            }
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}

