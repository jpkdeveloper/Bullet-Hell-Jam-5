using Abilities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

namespace Particles
{
    public class ParticleWrapper
    {
        public ParticleSystem ParticleSystem { get; private set; }
        public ParticleSO ParticleSO { get; private set; }
        private Particle[] particles;

        public ParticleWrapper(ParticleSO particleSO)
        {
            ParticleSO = particleSO;

            ParticleSystem = UnityEngine.Object.Instantiate(particleSO.ParticleSystemPrefab);
            Transform parent = ParticleManager.Instance.transform;
            AttachParticleSystem(parent);
        }

        public void Activate()
        {
            ParticleSystem.gameObject.SetActive(true);
            ParticleSystem.Play();
        }

        public void Deactivate()
        {
            ParticleSystem.gameObject.SetActive(false);
            ParticleSystem.Stop();
        }

        public void AttachParticleSystem(Transform parent)
        {
            ParticleSystem.transform.parent = parent;
            ParticleSystem.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            ParticleSystem.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        public void ChangeParticalSize(float size)
        {
            var mainModule = ParticleSystem.main;
            mainModule.startSize = size;

            particles = new Particle[ParticleSystem.main.maxParticles];

            int numParticlesAlive = ParticleSystem.GetParticles(particles);

            for (int i = 0; i < numParticlesAlive; i++)
            {
                particles[i].startSize = size;
            }


            ParticleSystem.SetParticles(particles, numParticlesAlive);
        }

        public void ReturnParticles()
        {
            ParticleManager.Instance.ReturnParticleSystemToPool(this);
        }
    }


    public class ParticleManager : StaticInstance<ParticleManager>
    {

        [field: SerializeField] public List<ParticleSO> ParticleSystemData { get; private set; }

        [SerializeField, Header("Pool")] int initalPoolSize = 500;
        [SerializeField] int poolExtension = 25;
        [SerializeField] float returnDelay = 2;

        private Dictionary<ParticleSO, Queue<ParticleWrapper>> particleSystemPools = new();


        private void Start()
        {
            foreach (ParticleSO p in ParticleSystemData)
            {
                CreateNewParticlePool(p);
            }
        }

        private void CreateNewParticlePool(ParticleSO particleSO)
        {
            particleSystemPools.Add(particleSO, new());
            ExtendParticlePool(particleSO, 1000);
        }

        private void ExtendParticlePool(ParticleSO particleSO, int amount)
        {

            for (int i = 0; i < amount; i++)
            {
                var particleWrapper = new ParticleWrapper(particleSO);
                particleWrapper.Deactivate();
                particleSystemPools[particleSO].Enqueue(particleWrapper);
            }
        }

        public ParticleWrapper RequestParticleSystem(ParticleSO ParticleSO)
        {
            if (!particleSystemPools.ContainsKey(ParticleSO))
            {
                CreateNewParticlePool(ParticleSO);
            }

            if (!particleSystemPools[ParticleSO].TryDequeue(out ParticleWrapper result))
            {
                ExtendParticlePool(ParticleSO, poolExtension);
                result = particleSystemPools[ParticleSO].Dequeue();
            }

            return result;
        }

        public void ReturnParticleSystemToPool(ParticleWrapper particleWrapper)
        {
            if (!particleSystemPools.ContainsKey(particleWrapper.ParticleSO))
            {
                return;
            }

            StartCoroutine(ReturnDelay());
            particleWrapper.AttachParticleSystem(transform);
            particleWrapper.Deactivate();

            particleSystemPools[particleWrapper.ParticleSO].Enqueue(particleWrapper);
        }

        public IEnumerator ReturnDelay()
        {
            yield return new WaitForSeconds(returnDelay);
        }
    }
}