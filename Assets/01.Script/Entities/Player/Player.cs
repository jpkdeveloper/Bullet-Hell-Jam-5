using Abilities;
using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

//script made by ryan soohoo :-)

namespace Entities
{

    public class Player : Entity<PlayerSO>
    {
        [SerializeField] private Rigidbody rigidBody;
        [SerializeField] public Transform model;
        [SerializeField] public Transform headAim;
        [SerializeField] private Animator anim;
        [SerializeField] private CameraFollow camFollow;
        [SerializeField] private float speed = 5;
        [SerializeField] private float turnSpeed = 360;
        [SerializeField] private Vector3 dirToMouse;

        private Vector3 raw_input;
        private Vector3 calculated_input;
        private Vector3 world_input;

        private Camera mainCamera;


        private float cooldownTime = 0.25f;
        private float nextFireTime = 0f;


        private Ability Ability;
        [Header("Temporary")] public AbilitySO abilitySO;
        [SerializeField] private LayerMask groundMask;

        public override int CurrentHealth
        {
            set
            {
                if (!IsActive) return;

                _currentHealth = value;

                if (_currentHealth >= _maxHealth)
                {
                    _currentHealth = _maxHealth;
                    //HealthBar.ToggleHealthBar(false);
                }

                else if (_currentHealth <= 0)
                {
                    //ReturnEntity();
                }

                else
                {
                    //HealthBar.ToggleHealthBar(true);
                }

                //HealthBar.SetHealthBarValue(_currentHealth, _maxHealth);
            }

            get
            {
                return _currentHealth;
            }
        }

        public override void Start()
        {
            mainCamera = Camera.main;
            Ability = new AbilityPrimary(abilitySO, this);
        }

        private void Update()
        {
            GatherInput();
            Look();
            world_input = model.transform.InverseTransformDirection(calculated_input.ToIso()).normalized * 2f;
            anim.SetFloat("x", world_input.x);
            anim.SetFloat("y", world_input.z);

            if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
            {
                Shoot();
            }
        }

        private void FixedUpdate()
        {
            Move();
        }

        private void GatherInput()
        {
            raw_input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
            calculated_input = Vector3.Lerp(raw_input, calculated_input, 8 * Time.deltaTime);
        }

        private void Move()
        {
            rigidBody.MovePosition(transform.position + raw_input.ToIso() * raw_input.normalized.magnitude * speed * Time.deltaTime);
        }

        private void Shoot()
        {
            var ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity, groundMask))
            {
                Ability.Cast(this, hitInfo.point);
                nextFireTime = Time.time + cooldownTime;
            }
            
        }

        private void Look()
        {
            if (raw_input == Vector3.zero) return;

            Quaternion rot = Quaternion.LookRotation(raw_input.ToIso(), Vector3.up);
            model.rotation = Quaternion.RotateTowards(model.rotation, rot, turnSpeed * Time.deltaTime);
        }

        protected override void SetMovementSpeed(int movementSpeed)
        {
            throw new System.NotImplementedException();
        }

        protected override void UpdateEntityStats()
        {
            int statValues = 0;

            foreach(StatUpgrade upgrade in EntityModifications.Instance.CurrentPlayerUpgrades[StatUpgradeType.Health])
            {
                statValues += upgrade.Value;
            }

            SetMaxHealth(EntitySO.DefaultHealth + statValues);

            foreach (StatUpgrade upgrade in EntityModifications.Instance.CurrentPlayerUpgrades[StatUpgradeType.MovementSpeed])
            {
                statValues += upgrade.Value;
            }

            SetMovementSpeed(EntitySO.DefaultHealth + statValues);
        }
    }
}

//credit for helper: https://gist.github.com/Matthew-J-Spencer/32b69cfc71446a9af0d697be2cee585d
public static class Helpers
{
    private static Matrix4x4 _isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
    public static Vector3 ToIso(this Vector3 input) => _isoMatrix.MultiplyPoint3x4(input);
}