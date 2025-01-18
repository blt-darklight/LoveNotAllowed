using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameFinishFlowStage : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入游戏结束阶段");
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {

    }
}
