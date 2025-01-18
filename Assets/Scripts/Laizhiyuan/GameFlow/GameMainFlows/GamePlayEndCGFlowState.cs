using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class GamePlayEndCGFlowState : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入End CG");
        GameObject.Find("EndCGDirector").GetComponent<PlayableDirector>().Play();
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {
        //GameObject.Find("CG").SetActive(false);
    }
}
