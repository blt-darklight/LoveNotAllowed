using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class SpeedUpSceneArea : SceneAreaBase
{
    public float speedUpValue; // 加速值
    private float playerSpeedBeforeEnter;
    protected override void EnterArea(IPlayer player)
    {
        Debug.Log("进入加速区域");
        playerSpeedBeforeEnter = player.playerData.moveSpeed;
        player.playerData.playerState = PlayerState.SpeedUp;
    }
    protected override void StayArea(IPlayer player)
    {
        player.playerData.moveSpeed = Mathf.Lerp(player.playerData.moveSpeed, playerSpeedBeforeEnter + speedUpValue, 0.7f);
    }

    protected override void ExitArea(IPlayer player)
    {
        Debug.Log("离开加速区域");
        DOTween.To(
            () => player.playerData.moveSpeed, 
            x => player.playerData.moveSpeed = x, 
            playerSpeedBeforeEnter, 
            0.5f
        ).OnComplete(()=>
        {
            player.playerData.playerState = PlayerState.Normal;
        });
    }
}
