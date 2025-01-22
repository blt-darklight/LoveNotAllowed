using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Encourage : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        AudioManager.instance.Play("Get");
        player.playerData.playerState = PlayerState.Invincible;
        GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.moveSpeed, x =>
        {
            player.playerData.invincible = false;
            player.playerData.moveSpeed = x;
            player.playerData.playerState = PlayerState.Normal;
        }, 2);
        player.playerData.moveSpeed += 7;
        player.playerData.invincible = true;
    }
}

