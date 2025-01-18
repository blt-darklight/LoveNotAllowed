using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class GamePlayStartCGFlowState : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入Start CG");
        GameObject.Find("StartCGDirector").GetComponent<PlayableDirector>().Play();
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {
        //GameObject.Find("StartCG").SetActive(false);
    }
}
