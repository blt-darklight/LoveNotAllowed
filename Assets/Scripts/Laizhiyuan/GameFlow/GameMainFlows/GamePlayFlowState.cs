using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayFlowState : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入GamePlay");
        AudioManager.instance.Play("MainTheme");
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {

    }
}
