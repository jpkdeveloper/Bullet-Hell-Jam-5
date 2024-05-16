using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[CreateAssetMenu(fileName ="Control Item",menuName = "Item/Control Item")]
public class ControlItem : ScriptableObject
{
    [SerializeField] Sprite itemImage;
    public Sprite ItemImage { get => itemImage; }

    [SerializeField] string description;
    public string Description { get => description; }

    public virtual void ActivateItem()
    {

    }
}
