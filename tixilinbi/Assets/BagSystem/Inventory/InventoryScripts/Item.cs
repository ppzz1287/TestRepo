using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Item",menuName ="Inventory/New Item")]
public class Item : ScriptableObject
{
    [TextArea]
    public string itemName;
    public Sprite itemImage;
    public int itemHeld;//物品持有数
    [TextArea]
    public string itemInfo;

    public bool equip;//是否是可装备物体
}
