using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{

    [CreateAssetMenu(menuName = "Entity/EnemySO")]
    public class EnemySO : EntitySO
    {
        [field: SerializeField, Header("Prefab")] public Enemy EnemyPrefab { get; private set; }
    }

}