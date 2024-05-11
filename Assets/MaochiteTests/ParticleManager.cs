using Abilities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ParticleWrapper
{
    public ParticleSystem ParticleSystem { get; private set; }
    public ParticleSO ParticleSO { get; private set; }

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
    }

    public void ReturnParticles()
    {
        ParticleManager.Instance.ReturnParticleSystemToPool(this);
    }
}


public class ParticleManager : StaticInstance<ParticleManager>
{

    [field: SerializeField] public List<ParticleSO> ParticleSystemData {  get; private set; }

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
        ExtendAbilityPool(particleSO, 1000);
    }

    private void ExtendAbilityPool(ParticleSO particleSO, int amount)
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
        if(!particleSystemPools.ContainsKey(ParticleSO))
        {
            CreateNewParticlePool(ParticleSO);
        }

        if(!particleSystemPools[ParticleSO].TryDequeue(out ParticleWrapper result))
        {
            ExtendAbilityPool(ParticleSO, poolExtension);
            result = particleSystemPools[ParticleSO].Dequeue();
        }

        return result;
    }

    public void ReturnParticleSystemToPool(ParticleWrapper particleSystem)
    {
        if (!particleSystemPools.ContainsKey(particleSystem.ParticleSO))
        {
            return;
        }

        StartCoroutine(ReturnDelay());
        particleSystem.AttachParticleSystem(transform);
        particleSystem.Deactivate();

        particleSystemPools[particleSystem.ParticleSO].Enqueue(particleSystem);
    }

    public IEnumerator ReturnDelay()
    {
        yield return new WaitForSeconds(returnDelay);
    }
}

