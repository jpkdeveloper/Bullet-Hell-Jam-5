using Entities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemOnGround : MonoBehaviour
{
    [SerializeField] ControlItem itemPackage;

    bool isUsed = false;

    private void Start()
    {
        isUsed = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")){
            GetItem();
        }
    }

    void GetItem()
    {
        if (isUsed) return;
        isUsed = true;

        RandomBoxManager.Instance.AddControlItem(itemPackage);//Add Item

        DestroyOnGround();
    }

    void DestroyOnGround()
    {
        Destroy(this.gameObject);
    }
}
