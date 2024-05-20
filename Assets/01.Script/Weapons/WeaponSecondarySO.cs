using Abilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Weapons
{

    [CreateAssetMenu(menuName = "Weapon/WeaponSecondarySO")]
    public class WeaponSecondarySO : WeaponPrimarySO
    {
        [field: SerializeField] public int AmmoCapacity { get; private set; }
    }
}