using NaughtyAttributes;
using Particles;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

namespace Audio
{
    public class AudioManager : StaticInstance<AudioManager>
    {
        public class AudioWrapper : MonoBehaviour
        {
            private bool isInitialized = false;

            private AudioSource audioSource;

            public bool Initialize(AudioSource audioSource)
            {
                if (isInitialized) return false;

                this.audioSource = audioSource;
                audioSource.transform.position = Vector3.zero;

                return true;
            }

            public AudioSource GetAudioSource()
            {
                return audioSource;
            }

            public AudioClip GetAudioClip()
            {
                return audioSource.clip;
            }

            public bool Play()
            {
                if (gameObject.activeInHierarchy) return false;
                gameObject.SetActive(true);

                audioSource.Play();

                return true;
            }

            public bool IsPlaying()
            {
                if(!gameObject.activeInHierarchy) return false;

                if(audioSource.isPlaying) return true;
                
                else
                {
                    gameObject.SetActive(false);
                    return false;
                }
            }
        }

        [SerializeField, Header("SFX Audio")] private List<AudioSource> SFX_Sources;
        [SerializeField] private float SFXMuffleRange = 5;
        [SerializeField] private float SFXMuffleTime = 0.1f;

        [SerializeField, Header("Background Audio")] private AudioSource BG_Source;


        [SerializeField, Header("Pool")] int initalPoolSize = 100;
        [SerializeField] int poolExtension = 25;

        [SerializeField] private AudioSource audioSourceTest;

        private Dictionary<AudioSource, Queue<AudioWrapper>> audioPools = new();
        private HashSet<AudioWrapper> currentDequeuedAudio = new(50);
        private List<AudioWrapper> audioToRemove = new(50);
        private List<(Vector3 pos, float time)> currentAudioPositions = new(50);
        private List<(Vector3 pos, float time)> audioPositionsToRemove = new(50);

        private void Start()
        {
            foreach (AudioSource audioSource in SFX_Sources)
            {
                CreateNewAudioPool(audioSource);
            }

            Instantiate(BG_Source).Play();
            //BG_Source.Play();
        }

        private void CreateNewAudioPool(AudioSource audioSource)
        {
            audioPools.Add(audioSource, new());
            ExtendAudioPool(audioSource, initalPoolSize);
        }

        private void ExtendAudioPool(AudioSource audioSource, int amount)
        {

            for (int i = 0; i < amount; i++)
            {


                AudioSource newAudio = Instantiate(audioSource, Vector3.zero, Quaternion.identity, transform);
                AudioWrapper audioWrapper = newAudio.AddComponent<AudioWrapper>();
                audioWrapper.gameObject.SetActive(false);
                audioWrapper.Initialize(newAudio);

                audioPools[audioSource].Enqueue(audioWrapper);
            }
        }

        public AudioWrapper RequestAudioClip(AudioSource audioClip)
        {
            if (!audioPools.ContainsKey(audioClip))
            {
                CreateNewAudioPool(audioClip);
            }

            if (!audioPools[audioClip].TryDequeue(out AudioWrapper result))
            {
                ExtendAudioPool(audioClip, poolExtension);
                result = audioPools[audioClip].Dequeue();
            }

            currentDequeuedAudio.Add(result);

            return result;
        }

        public void ReturnAudioToPool(AudioWrapper wrapper)
        {
            if (!audioPools.ContainsKey(wrapper.GetAudioSource()))
            {
                return;
            }

            audioPools[wrapper.GetAudioSource()].Enqueue(wrapper);
            currentDequeuedAudio.Remove(wrapper);
        }

        public void SpawnTestAudio(Vector3 position)
        {

            foreach (var audioPosition in currentAudioPositions)
            {
                float distance = Vector3.Distance(position, audioPosition.pos);

                if (distance < SFXMuffleRange)
                {
                    return;
                }
            }

            var source = RequestAudioClip(audioSourceTest);

            currentAudioPositions.Add((position, Time.time));
            source.transform.position = position;
            source.Play();
        }

        [Button(enabledMode: EButtonEnableMode.Playmode)]
        public void SpawnTestAudio()
        {
            var source = RequestAudioClip(audioSourceTest);
            source.transform.position = Vector3.zero;

            source.Play();
        }

        private void Update()
        {

            audioToRemove.Clear();
            audioPositionsToRemove.Clear();

            foreach (var currentAudio in currentAudioPositions)
            {

                if (Time.time - currentAudio.time >= SFXMuffleTime)
                {
                    audioPositionsToRemove.Add(currentAudio);
                }
            }

            for (int i = audioPositionsToRemove.Count - 1; i >= 0; i--)
            {
                currentAudioPositions.Remove(audioPositionsToRemove[i]);
            }

            foreach (AudioWrapper audioWrapper in currentDequeuedAudio)
            {
                if(!audioWrapper.IsPlaying())
                {
                    audioToRemove.Add(audioWrapper);
                }
            }

            for (int i = audioToRemove.Count - 1; i >= 0; i--)
            {
                ReturnAudioToPool(audioToRemove[i]);
            }
        }
    }

}