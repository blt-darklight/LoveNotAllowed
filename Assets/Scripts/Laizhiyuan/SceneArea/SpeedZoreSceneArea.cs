using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 场景僵直区域
/// </summary>
public class SpeedZoreSceneArea : SceneAreaBase
{
    public float stiffTime = 0.5f;
    private Dictionary<IPlayer,float> playersStiff = new Dictionary<IPlayer, float>();
    protected override void EnterArea(IPlayer player)
    {
        //处于无敌状态不受僵直影响
        if(player.playerData.invincible)return;
        GameTimerTool.Instance.MakeTimer<bool>(
            ()=>false,
            x=>
            {
                player.playerData.isStiff = x;
            },
            stiffTime
        );
        player.playerData.isStiff = true;
        Debug.Log("进入僵直区域");
    }

    // override protected void StayArea(IPlayer player)
    // {
    //     if(playersStiff.ContainsKey(player) && player.playerData.isStiff){
    //         Debug.Log("僵直中");
    //         playersStiff[player] -= Time.deltaTime;
    //         if(playersStiff[player] <= 0){
    //             player.playerData.isStiff = false;
    //         }
    //     }
    // }

    protected override void ExitArea(IPlayer player)
    {
        Debug.Log("离开僵直区域");
    }

}
