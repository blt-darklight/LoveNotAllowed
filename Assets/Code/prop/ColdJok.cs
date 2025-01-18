using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdJok : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 冷笑话");
        if (!player.playerData.invincible)
        {
           
            GameTimerTool.Instance.MakeTimer(() => player.playerData.moveSpeed, x =>
            {
                player.playerData.moveSpeed = x;
            }, 1);
            player.playerData.moveSpeed /= 10;
            Debug.Log("使用道具后 速度:" + player.playerData.moveSpeed);
        }
        else
        {
            Debug.Log("无敌未触发");
        }
    }
}
