using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [Header("Detection Settings")]
    public Transform player; // 拖拽玩家
    public float detectionRadius = 3f; // 检测半径

    [Header("UI Settings")]
    public CanvasGroup uiCanvasGroup; // 拖拽带有CanvasGroup的UI根对象
    public float fadeDuration = 0.5f; // 淡入淡出的持续时间（秒）

    private bool isPlayerInRange = false;
    private bool isFading = false; // 防止协程重叠

    private void Update()
    {
        if (player != null && uiCanvasGroup != null && !isFading)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            bool inRange = distance <= detectionRadius;

            // 状态改变且没有在淡入淡出过程中，才启动协程
            if (inRange != isPlayerInRange)
            {
                isPlayerInRange = inRange;
                StartCoroutine(FadeUI(inRange)); // true=淡入, false=淡出
            }
        }
    }

    /// <summary>
    /// 协程：平滑改变UI的透明度
    /// </summary>
    /// <param name="fadeIn">true为淡入，false为淡出</param>
    private System.Collections.IEnumerator FadeUI(bool fadeIn)
    {
        isFading = true;

        float startAlpha = uiCanvasGroup.alpha;
        float targetAlpha = fadeIn ? 1f : 0f;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            // 线性插值，平滑过渡
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            uiCanvasGroup.alpha = newAlpha;
            yield return null; // 等待一帧
        }

        // 确保最终值准确（避免浮点数误差）
        uiCanvasGroup.alpha = targetAlpha;
        isFading = false;
    }
}
