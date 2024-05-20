using Modifications;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Weapons;

namespace Events
{
    public enum PickupType
    {
        Weapon,
        StatModifier,
        Health,
    }

    [RequireComponent(typeof(Collider))]
    public class ItemPickupEvent : MonoBehaviour
    {

        [field: SerializeField] public PickupType PickupType { get; private set; }


        [field: SerializeField, ShowIf("PickupType", PickupType.Weapon)] 
        public WeaponSecondarySO WeaponPickup { get; private set; }

        [field: SerializeField, ShowIf("PickupType", PickupType.StatModifier)]
        public StatModifier StatModifier { get; private set; }


        //[field: SerializeField, ShowIf("PickupType", PickupType.Health)]
        //public int HealthRecovery { get; private set; }

        private void OnTriggerEnter(Collider other)
        {
            if(other.TryGetComponent(out IPlayer player))
            {
                if(PickupType == PickupType.Weapon)
                {
                    player.ChangeWeapon(WeaponPickup);             
                }

                if (PickupType == PickupType.StatModifier)
                {
                    EntityModifications.Instance.InsertStatModifier(StatModifier);
                }
            }
        }
    }
}