using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class sliderder : MonoBehaviour
{
     public Transform character1; // 场上角色1的 Transform 组件
    public Transform character2; // 场上角色2的 Transform 组件
    public Image characterIcon1; // 角色1头像 Image 组件
    public Image characterIcon2; // 角色2头像 Image 组件
    public Slider slider1; // 角色1的进度条 Slider 组件
    public Slider slider2; // 角色2的进度条 Slider 组件
    public Transform[] trackMarkers; // 轨道上的标记点
    public RectTransform progressBarBackground; // 进度条背景的 RectTransform 组件
    [SerializeField]public float offset;

    void Start()
    {
        // 设置 UI 元素的锚点和枢轴
        SetAnchorAndPivot(characterIcon1.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f));
        SetAnchorAndPivot(characterIcon2.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f));

        // 初始化 UI 元素的起始位置
        characterIcon1.rectTransform.anchoredPosition = new Vector2(0, 0);
        characterIcon2.rectTransform.anchoredPosition = new Vector2(0, 0);

        // 确保 UI 元素的父对象是进度条背景
        characterIcon1.transform.SetParent(progressBarBackground, false);
        characterIcon2.transform.SetParent(progressBarBackground, false);

        // 动态获取进度条背景的宽度
        float progressBarWidth = progressBarBackground.rect.width;

        // 计算角色1和角色2在轨道上的初始位置
        float characterPositionX1 = character1.position.x;
        float iconPositionX1 = CalculateIconPosition(characterPositionX1, trackMarkers, progressBarWidth);
        characterIcon1.rectTransform.anchoredPosition = new Vector2(iconPositionX1, 0);
        slider1.value = iconPositionX1 / progressBarWidth;

        float characterPositionX2 = character2.position.x;
        float iconPositionX2 = CalculateIconPosition(characterPositionX2, trackMarkers, progressBarWidth);
        characterIcon2.rectTransform.anchoredPosition = new Vector2(iconPositionX2, 0);
        slider2.value = iconPositionX2 / progressBarWidth;
    }

    void Update()
    {
        // 动态获取进度条背景的宽度
        float progressBarWidth = progressBarBackground.rect.width;

        // 计算角色1在轨道上的位置
        float characterPositionX1 = character1.position.x;
        float iconPositionX1 = CalculateIconPosition(characterPositionX1, trackMarkers, progressBarWidth);
        characterIcon1.rectTransform.anchoredPosition = new Vector2(iconPositionX1-offset, 0);
        slider1.value = iconPositionX1 / progressBarWidth;

        // 计算角色2在轨道上的位置
        float characterPositionX2 = character2.position.x;
        float iconPositionX2 = CalculateIconPosition(characterPositionX2, trackMarkers, progressBarWidth);
        characterIcon2.rectTransform.anchoredPosition = new Vector2(iconPositionX2-offset, 0);
        slider2.value = iconPositionX2 / progressBarWidth;
    }

    float CalculateIconPosition(float characterPositionX, Transform[] trackMarkers, float progressBarWidth)
    {
        float totalLength = 0f;
        for (int i = 0; i < trackMarkers.Length - 1; i++)
        {
            totalLength += trackMarkers[i + 1].position.x - trackMarkers[i].position.x;
        }

        float currentLength = 0f;
        for (int i = 0; i < trackMarkers.Length - 1; i++)
        {
            if (characterPositionX >= trackMarkers[i].position.x && characterPositionX <= trackMarkers[i + 1].position.x)
            {
                currentLength += characterPositionX - trackMarkers[i].position.x;
                break;
            }
            currentLength += trackMarkers[i + 1].position.x - trackMarkers[i].position.x;
        }

        float iconPositionX = (currentLength / totalLength) * progressBarWidth;
        return iconPositionX;
    }

    void SetAnchorAndPivot(RectTransform rectTransform, Vector2 anchor, Vector2 pivot)
    {
        rectTransform.anchorMin = anchor;
        rectTransform.anchorMax = anchor;
        rectTransform.pivot = pivot;
    }
}
