using Abilities;
using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Weapons
{
    public class WeaponSecondary
    {
        public WeaponSecondarySO WeaponSecondarySO {  get; private set; }
        public int CurrentAmmo { get; private set; }
        public Ability Ability { get; private set; }

        public WeaponSecondary(WeaponSecondarySO weaponSecondarySO, IEntity entity)
        {
            WeaponSecondarySO = weaponSecondarySO;
            Ability = new AbilityPrimary(weaponSecondarySO.AbilitySO, entity);
            CurrentAmmo = weaponSecondarySO.AmmoCapacity;
        }

        public bool ShootWeapon(Vector3 target)
        {
            if (CurrentAmmo > 0 && Ability.TryCast(target, out _))
            {
                CurrentAmmo--;

                if(CurrentAmmo <= 0)
                {
                    PlayerManager.Instance.Player.DiscardSecondary();
                }

                return true;
            }

            return false;
        }
    }
}