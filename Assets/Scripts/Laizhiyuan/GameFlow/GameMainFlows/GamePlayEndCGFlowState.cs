using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayEndCGFlowState : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入End CG");
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {
        GameObject.Find("CG").SetActive(false);
    }
}
