using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GameBeforBegingPlayFlowState : AbstractGameFlowStage
{
    private float time = 0;
    protected override void OnFlowEnter()
    {
        Debug.Log("进入游戏开始阶段");
        GameObject.Find("Player01").GetComponent<PlayerController>().playerData.isStiff = false;
        GameObject.Find("Player02").GetComponent<PlayerController>().playerData.isStiff = false;
    }

    protected override void OnFlowUpdate()
    {
        time += Time.deltaTime;
        if(time>1)
        {
            GameObject.Find("Player01_Camera").GetComponent<CameraController>().BegingFollow(GameObject.Find("Player01").transform);
            GameObject.Find("Player02_Camera").GetComponent<CameraController>().BegingFollow(GameObject.Find("Player02").transform);
            EnterNext();
        }
    }

    protected override void OnFlowExit()
    {

    }
}