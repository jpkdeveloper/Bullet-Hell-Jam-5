using Abilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Weapons
{
    public class WeaponPrimary
    {
        public WeaponPrimarySO WeaponPrimarySO {  get; private set; }
        public Ability Ability { get; private set; }

        public WeaponPrimary(WeaponPrimarySO primaryWeaponSO, IEntity entity)
        {
            WeaponPrimarySO = primaryWeaponSO;
            Ability = new AbilityPrimary(primaryWeaponSO.AbilitySO, entity);
        }

        public void ShootWeapon(Vector3 target)
        {
            Ability.TryCast(target, out _);
        }

    }
}