using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class SpeedDownSceneArea : SceneAreaBase
{
    public float speedDownValue; // 减速值
    private float playerSpeedBeforeEnter;
    protected override void EnterArea(IPlayer player)
    {
        Debug.Log("进入减速区域");
        playerSpeedBeforeEnter = player.playerData.moveSpeed;
    }
    protected override void StayArea(IPlayer player)
    {
        player.playerData.moveSpeed = Mathf.Lerp(player.playerData.moveSpeed, Mathf.Clamp(playerSpeedBeforeEnter - speedDownValue,0,1000), 0.7f);
    }

    protected override void ExitArea(IPlayer player)
    {
        Debug.Log("离开减速区域");
        DOTween.To(
            () => player.playerData.moveSpeed, 
            x => player.playerData.moveSpeed = x, 
            playerSpeedBeforeEnter, 
            0.5f
        );
    }
}
