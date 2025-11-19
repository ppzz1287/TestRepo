using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PickupUIManager : MonoBehaviour
{
    public static PickupUIManager Instance;

    public Button pickupButton; // 在 Inspector 中拖入你的按钮
  
    public ItemOnWorld currentTarget;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 可选，防止场景切换丢失
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 初始化按钮
        if (pickupButton != null)
        {
            pickupButton.onClick.AddListener(OnPickupClicked);
            pickupButton.gameObject.SetActive(false); // 默认隐藏
        }
    }

    public void ShowPickupButton(ItemOnWorld item)
    {
        currentTarget = item;
        pickupButton.gameObject.SetActive(true);
    }

    public void HidePickupButton()
    {
        pickupButton.gameObject.SetActive(false);
        currentTarget = null;
    }

    public void OnPickupClicked()
    {
        if (currentTarget != null)
        {
            currentTarget.PickUp(); // 执行拾取
        }
        HidePickupButton();
    }
}
