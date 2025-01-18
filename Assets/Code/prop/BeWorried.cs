using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeWorried : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        if (!player.playerData.invincible)
        {
            Debug.Log("使用道具 烦恼");
            GameTimerTool.Instance.MakeTimer(() => player.playerData.moveSpeed, x =>
            {
                player.playerData.moveSpeed = x;
            }, 1);
            player.playerData.moveSpeed = 0;
        }
    }
}
