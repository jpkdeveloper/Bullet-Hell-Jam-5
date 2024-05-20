using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{
    [CreateAssetMenu(menuName = "Entity/DestructableSO")]
    public class DestructableSO : EntitySO
    {
        //[field: SerializeField] public RandomWeaponContent RandomWeaponContent { get; private set; }

        [field: SerializeField] public Destructable DestructablePrefab { get; private set; }
    }

}