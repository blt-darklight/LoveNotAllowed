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
        AudioManager.instance.Play("OP");
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {
        AudioManager.instance.Stop("OP");
        //GameObject.Find("StartCG").SetActive(false);
    }
}
