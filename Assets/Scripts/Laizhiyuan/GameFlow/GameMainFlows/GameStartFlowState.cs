using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStartFlowState : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入游戏开始阶段");
        AudioManager.instance.Play("Title");
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {
        AudioManager.instance.Stop("Title");
    }
}
