using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemCreator", menuName = "Item/Item Creator")]
public class ItemCreator : ScriptableObject
{
    [SerializeField] List<GameObject> items = new List<GameObject>();

    public void CreateItem(Vector3 position)
    {
        position.y = 0;

        GameObject item = items[Random.Range(0, items.Count)];

        item = Instantiate(item, position, item.transform.rotation);

        LevelManager.Instance.AddAditionalObj(item);
    }
}
