using NaughtyAttributes;
using Particles;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{
    public class Destructable : MonoBehaviour, IEntity
    {
        [field: SerializeField] public DestructableSO DestructableSO { get; protected set; }
        public EntitySO EntitySO => DestructableSO;
        public virtual GameObject GameObject => gameObject;
        public virtual Transform Transform => gameObject.transform;
        public virtual Guid TargetID { get; protected set; }
        public bool IsActive { get; protected set; } = false;
        [SerializeField, ReadOnly, Header("CurrentStats")] protected int _currentHealth = 0;
        int maxHp;
        [SerializeField] protected ParticleSO deathParticles;

        [SerializeField] List<GameObject> rewards;

        Renderer rd;

        public int CurrentHealth
        {
            set
            {
                if (!IsActive) return;

                if (value < _currentHealth)
                {
                    _currentHealth--;//Damage only with 1 hp per one damage
                    rd.material.SetFloat("_Amount", 0.5f - (float)_currentHealth / maxHp * 0.5f);
                }

                else _currentHealth = value;

                if (_currentHealth <= 0)
                {
                    DestroyEntity();
                }
            }

            get
            {
                return _currentHealth;
            }
        }

        public void DestroyEntity()
        {
            //DestructableSO.RandomWeaponContent;
            var system = ParticleManager.Instance.RequestParticleSystem(deathParticles);
            system.SetOrientation(transform.position, transform.rotation);
            system.Activate();
            Destroy(gameObject);

            Vector3 pos = this.transform.position;
            pos.y = 0;
            Instantiate(rewards[UnityEngine.Random.Range(0, rewards.Count)], pos, Quaternion.identity);
        }


        private void Start()
        {
            IsActive = true;
            CurrentHealth = DestructableSO.DefaultHealth;

            rd = gameObject.GetComponent<Renderer>();

            maxHp = _currentHealth;
        }
    }

}