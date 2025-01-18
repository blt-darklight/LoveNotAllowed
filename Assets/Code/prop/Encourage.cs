using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Encourage : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 鼓励");
        GameTimerTool.Instance.MakeTimer(() => player.playerData.moveSpeed, x =>
        {
            player.playerData.invincible = false;
            //Debug.Log("无敌失效");
        }, 2);
        player.playerData.invincible = true;
        //Debug.Log("使用道具后 无敌:"+ player.playerData.invincible);
    }
}

