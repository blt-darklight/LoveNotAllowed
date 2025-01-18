using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Happly : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 开心");
        GameTimerTool.Instance.MakeTimer(() => player.playerData.moveSpeed, x =>
        {
            player.playerData.moveSpeed = x;
        }, 1);
        player.playerData.moveSpeed += 10;
        Debug.Log("使用道具后 移动:" + player.playerData.moveSpeed);
    }
}
