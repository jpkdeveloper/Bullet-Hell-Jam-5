using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Entities
{
    public class PlayerManager : StaticInstance<PlayerManager>
    {
        [field: SerializeField] public Player Player { get; private set; }
    }
}