using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    /* static InventoryManager instance;
     public Inventory myBag;
     public GameObject slotGrid;
     public Slot slotPrefab;
     public TMP_Text itemInformation;
     //public TMP_Text itemBasic;//名字
     private void Awake()
     {
         if (instance != null)
         {
             Destroy(this);
         }
         instance = this;
     }

     private void OnEnable()
     {
         RefreshItem();
         instance.itemInformation.text = "";
         //instance.itemBasic.text = "";
     }

     public static void UpdateItemInfo(string itemDescription)
     {
         instance.itemInformation.text = itemDescription;
     }
     //public static void UpdateItemName(string itemBasement)
     //{
     //    instance.itemBasic.text = itemBasement;
     //}
     public static void CreateNewItem(Item item)
     {
         Slot newItem = Instantiate(instance.slotPrefab, instance.slotGrid.transform.position, Quaternion.identity);
         newItem.gameObject.transform.SetParent(instance.slotGrid.transform);
         newItem.slotItem = item;
         newItem.slotImage.sprite = item.itemImage;
         newItem.slotNum.text = item.itemHeld.ToString();
     }

     public static void RefreshItem()
     {
         for(int i=0;i<instance.slotGrid.transform.childCount;i++)
         {
             if (instance.slotGrid.transform.childCount == 0)
                 break;
             Destroy(instance.slotGrid.transform.GetChild(i).gameObject);
         }
         for(int i=0;i<instance.myBag.itemList.Count;i++)
         {
             CreateNewItem(instance.myBag.itemList[i]);
         }
     }*/

    // 单例
    static InventoryManager instance;
    public static InventoryManager Instance => instance;

    // 背包数据
    public Inventory myBag;

    // UI 引用
    public GameObject inventoryPanel; // ← 新增：整个背包面板（全屏那个）
    public GameObject slotGrid;
    public Slot slotPrefab;
    public TMP_Text itemInformation;
    public TMP_Text itemNameText;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        // 初始化：默认隐藏背包
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    // 打开背包
    public void ShowInventory()
    {
        if (inventoryPanel == null) return;

        inventoryPanel.SetActive(true);
        RefreshItem();
        itemInformation.text = "";
        Time.timeScale = 0f; // 暂停游戏
    }

    // 关闭背包
    public void HideInventory()
    {
        if (inventoryPanel == null) return;

        inventoryPanel.SetActive(false);
        Time.timeScale = 1f; // 恢复游戏
    }

    // 切换背包（按一次开，再按一次关）
    public void ToggleInventory()
    {
        if (inventoryPanel.activeSelf)
            HideInventory();
        else
            ShowInventory();
    }

    // ========== 以下是你原有的功能，稍作优化 ==========

    /*public static void UpdateItemInfo(string itemDescription)
    {
        if (instance == null || instance.itemInformation == null) return;
        instance.itemInformation.text = itemDescription;
    }*/

    public static void UpdateItemSelected(Item item)
    {
        if (instance == null) return;

        if (item != null)
        {
            instance.itemNameText?.SetText(item.itemName);      // 更新名称
            instance.itemInformation?.SetText(item.itemInfo);   // 更新描述
        }
        else
        {
            instance.itemNameText?.SetText("");
            instance.itemInformation?.SetText("");
        }
    }

    public static void CreateNewItem(Item item)
    {
        if (instance == null) return;

        Slot newItem = Instantiate(instance.slotPrefab, Vector3.zero, Quaternion.identity);
        newItem.transform.SetParent(instance.slotGrid.transform, false); // false 避免缩放继承
        newItem.slotItem = item;
        newItem.slotImage.sprite = item.itemImage;
        newItem.slotNum.text = item.itemHeld.ToString();
    }

    public static void RefreshItem()
    {
        if (instance == null || instance.slotGrid == null) return;

        // 清空现有槽位
        foreach (Transform child in instance.slotGrid.transform)
        {
            Destroy(child.gameObject);
        }

        // 重新创建
        if (instance.myBag?.itemList != null)
        {
            for (int i = 0; i < instance.myBag.itemList.Count; i++)
            {
                CreateNewItem(instance.myBag.itemList[i]);
            }
        }
    }

}