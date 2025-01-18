using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class slider : MonoBehaviour
{
    public Transform endposition;
    public Transform startposition;
    public Transform current;
    private float distancepercent;
    private float alldistance;
    private float currentdistance;
    private float Reactdistance; 
    public RectTransform rectTransform; // UI元素的RectTransform组件
    public RectTransform UIstartPosition; // 起始位置
    private RectTransform UIcurrentPosition;
    public RectTransform endPosition; // 结束位置


    public static float CalculateDistance(Transform end, Transform start)
    {
        float alldistance = end.position.x - start.position.x;
        return alldistance;
    }

    public static float CalculateCurrentDistance(Transform current, Transform start)
    {
        float currentdistance = current.position.x - start.position.x;
        return currentdistance;
    }
    public static float CalculateReactDistance(RectTransform end, RectTransform start)
    {
        float  Reactdistance = end.position.x - start.position.x;
        return Reactdistance;
    }

    private void Start()
    {
         alldistance = CalculateDistance(endposition, startposition);
       
        Reactdistance=CalculateReactDistance(endPosition, UIstartPosition);
        rectTransform = GetComponent<RectTransform>(); // 获取RectTransform组件
        UIstartPosition = rectTransform; // 设置起始位置为当前位置
        UIcurrentPosition = rectTransform;
       
        
    }

    private void Update()
    {
        currentdistance = CalculateCurrentDistance(current, startposition);
        distancepercent=currentdistance/alldistance;
        Reactdistance*=distancepercent;
        
        UIcurrentPosition.anchoredPosition=UIstartPosition.anchoredPosition+new Vector2(Reactdistance,0f);
        
        
        rectTransform = UIcurrentPosition; // 更新UI元素的位置
    }
}
