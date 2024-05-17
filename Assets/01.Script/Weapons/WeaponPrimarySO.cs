using Abilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Weapons
{
    [CreateAssetMenu(menuName = "Weapon/WeaponPrimarySO")]
    public class WeaponPrimarySO : ScriptableObject
    {
        [field: SerializeField] public GameObject WeaponMeodelPrefab { get; private set; }

        [field: SerializeField] public MeshRenderer WeaponModel { get; private set; }
        [field:SerializeField] public  List<Material> WeaponMaterial { get; private set; }
        
        [field: SerializeField] public AbilityPrimarySO AbilitySO { get; private set; }
    }
}
