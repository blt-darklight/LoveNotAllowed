using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thunder : MonoBehaviour, ISceneItem
{
    public bool effectSelf => false;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 打雷");
        if (!player.playerData.invincible) {
            
            GameTimerTool.Instance.MakeTimer(() => player.playerData.moveSpeed, x =>
            {
                player.playerData.isStiff = false;
            }, 1);
            player.playerData.isStiff = true;
            //Debug.Log("使用道具后 僵直:" + player.playerData.isStiff);
        }
        else
        {
            //Debug.Log("无敌未触发");
        }
    }
}
