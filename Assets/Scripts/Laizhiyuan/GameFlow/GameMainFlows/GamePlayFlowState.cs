using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayFlowState : AbstractGameFlowStage
{
    protected override void OnFlowEnter()
    {
        Debug.Log("进入GamePlay");
        AudioManager.instance.Play("MainTheme");
        CanvasGroup canvasGroup = GameObject.Find("UI Variant change").GetComponent<CanvasGroup>();
        DOTween.To(()=>canvasGroup.alpha,x=>canvasGroup.alpha=x,1,0.5f);
    }

    protected override void OnFlowUpdate()
    {
    }

    protected override void OnFlowExit()
    {

    }
}
