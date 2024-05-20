using Abilities;
using Modifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Weapons;

//script made by ryan soohoo :-)bas

namespace Entities
{

    public class Player : Entity<PlayerSO>, IPlayer
    {
        public WeaponSecondary WeaponSecondary { get; private set; } = null;

        [SerializeField, Header("Player Profile")] private PlayerSO playerSO;

        [SerializeField, Header("Player Components")] private Rigidbody rigidBody;

        [Header("Camera Components")]
        [SerializeField] private CameraFollow camFollow;
        [SerializeField] private Vector3 dirToMouse;

        [Header("Controller Components")]
        [SerializeField, Range(1, 20)] private float inputSmoothing = 8f;

        [Header("Invincibility Component")]
        [SerializeField, Range(0, 20)] float invincibilityDuration = 1.5f;
        float invincibilityTimer = 0f;
        bool isInvincible = false;

        private Vector3 raw_input;
        private Vector3 calculated_input;
        private Vector3 world_input;

        private Camera mainCamera;

        [SerializeField] private LayerMask groundMask;

        public PlayerSO PlayerSO => (PlayerSO)EntitySO;
        public override int CurrentHealth
        {
            set
            {
                if (!IsActive) return;

                if (_currentHealth > value)
                {
                	if (isInvincible)
                    {
                        return;
                    }
                	isInvincible = true;
                    invincibilityTimer = invincibilityDuration;
                	
                    _currentHealth -= 1;//Damage only with 1 hp per one damage
                    HitEffect();
                }
                else
                {
                    _currentHealth = value;
                    HealEffect();
                }

                _currentHealth = _currentHealth < 0 ? 0 : _currentHealth;

                if (_currentHealth >= _maxHealth)
                {
                    _currentHealth = _maxHealth;
                }

                OnHealthChanged?.Invoke(_currentHealth);

                if (_currentHealth <= 0)
                {
                    //Defeat scenario
                    DestroyEntity();
                }
                else
                {
                    
                }


                //HealthBar.SetHealthBarValue(_currentHealth, _maxHealth);
            }

            get
            {
                return _currentHealth;
            }
        }

        protected override void SetMaxHealth(int maxHealth)
        {
            if (!IsActive) return;

            int changeAmount = maxHealth - _maxHealth;
            _maxHealth = maxHealth;

            if (_maxHealth < 1)
            {
                _maxHealth = 1;
            }

            if (_currentHealth >= _maxHealth)
            {
                _currentHealth = _maxHealth;

                //healthBar.ToggleHealthBar(false);
            }

            else
            {
                _currentHealth +=changeAmount;
                //healthBar.ToggleHealthBar(true);
            }

            OnHealthChanged?.Invoke(_currentHealth);

            //healthBar.SetHealthBarValue(_currentHealth, _maxHealth);

        }

        protected override void Start()
        {
            //Set default Effect setting
            InitEffect();

            AssignEntity(playerSO);

            mainCamera = Camera.main;

            GameManager.Instance.OnGameOver.AddListener(OnGameOver);
            GameManager.Instance.OnGameClear.AddListener(OnGameOver);

            //Add weapon model to models hand
            SetWeaponModel();

            Debug.Log("In");
        }

        protected override void Update()
        {
            GatherInput();
            Look();

            world_input = model.transform.InverseTransformDirection(calculated_input.ToIso()).normalized * 2f;
            anim.SetFloat("x", world_input.x);
            anim.SetFloat("y", world_input.z);


            if (isInvincible)
            {
   
                invincibilityTimer -= Time.deltaTime;

                if (invincibilityTimer <= 0f)
                {

                    isInvincible = false;
                }
            }

            if (Input.GetMouseButton(0))
            {
                Shoot(CameraFollow.Instance.AimLook.transform.position);
            }
        }

        private void FixedUpdate()
        {
            Move();
        }

        private void GatherInput()
        {
            raw_input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
            raw_input.Normalize();

            calculated_input = Vector3.Lerp(raw_input, calculated_input, inputSmoothing * Time.deltaTime);
        }

        private void Move()
        {
            rigidBody.MovePosition(rigidBody.position + raw_input.ToIso() * movementSpeed * Time.deltaTime);
        }

        private void Look()
        {
            //if (raw_input == Vector3.zero) return;

            Vector3 lookDir = CameraFollow.Instance.AimLook.transform.position - transform.position;
            Quaternion rot = Quaternion.identity;

            if (lookDir != Vector3.zero)
            {
                rot = Quaternion.LookRotation(lookDir, Vector3.up);
            }

            if (rot != Quaternion.identity)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed * Time.deltaTime);
            }
        }

        public override bool Shoot(Vector3 pos)
        {
            if (Time.timeScale < 0.1f) return false;

            if(WeaponSecondary != null)
            {
                if( WeaponSecondary.ShootWeapon(pos))
                {
                    return true;
                }
            }

            else if(WeaponPrimary.ShootWeapon(pos))
            {
                return true;
            }

            return false;
        }

        public void DiscardSecondary()
        {
            WeaponSecondary = null;
            ChangeWeapon(WeaponPrimarySO);
        }


        public bool ChangeWeapon(WeaponPrimarySO weaponSO)
        {

            if (weaponSO is WeaponSecondarySO secondarySO)
            {
                WeaponSecondary = new(secondarySO, this);
            }

            else
            {
                WeaponPrimary = new(weaponSO, this);
            }

            WeaponPrimary = new(weaponSO, this);

            if (!weaponSO.WeaponMeodelPrefab) return true;

            ChangeWeaponModel(weaponSO);

            return true;
        }

        protected void ChangeWeaponModel(WeaponPrimarySO weaponSO)
        {
            //Change weapon model with new weapon
            GameObject newWeaponModel = Instantiate(weaponSO.WeaponMeodelPrefab, handTr);
            newWeaponModel.transform.localPosition = weaponModel.transform.localPosition;
            newWeaponModel.transform.localRotation = weaponModel.transform.localRotation;

            weaponModel.AddComponent(typeof(Rigidbody));

            Destroy(weaponModel);
            weaponModel = newWeaponModel;
        }

        protected override void SetWeaponModel()
        {
            Transform[] allChilds = anim.transform.GetComponentsInChildren<Transform>();
            foreach (Transform child in allChilds)
            {
                if (child.name == handTrName)
                {
                    handTr = child;
                    break;
                }
            }
            if (handTr == null) return;

            if (WeaponSecondary != null)
            {
                var weaponSO = WeaponSecondary.WeaponSecondarySO;

                weaponModel = Instantiate(weaponSO.WeaponMeodelPrefab, handTr);
            }

            else
            {
                weaponModel = Instantiate(WeaponPrimarySO.WeaponMeodelPrefab, handTr);
            }

            weaponModel.transform.localPosition = weaponLocalPos;
            weaponModel.transform.localRotation = Quaternion.Euler(weaponLocalRot);
        }


        public override void UpdateEntityStats()
        {
            SetMaxHealth(EntityModifications.Instance.GetHealthModified(EntitySO));
            SetMovementSpeed(EntityModifications.Instance.GetMovementModified(EntitySO));

            WeaponPrimary.Ability.UpdateAbilityStats();
        }

        protected override void DestroyEntity()
        {
            GameManager.Instance.ChangeGameState(GameState.OVER);

            base.DestroyEntity();
        }

        public void OnGameOver()
        {
            this.enabled = false;
        }
    }
}

//credit for helper: https://gist.github.com/Matthew-J-Spencer/32b69cfc71446a9af0d697be2cee585d
public static class Helpers
{
    private static Matrix4x4 _isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
    public static Vector3 ToIso(this Vector3 input) => _isoMatrix.MultiplyPoint3x4(input);
}