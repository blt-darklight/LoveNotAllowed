using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayerSelectFlowState : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入游戏玩家选择阶段");
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {

    }
}
