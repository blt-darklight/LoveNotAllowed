using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayFlowState : AbstractGameFlowStage
{
   protected override void OnFlowEnter()
    {
        Debug.Log("进入CG");
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {

    }
}
