using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Encourage : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        AudioManager.instance.Play("Get");
        Debug.Log("ʹ�õ��� ����");
        player.playerData.playerState = PlayerState.Invincible;
        GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.moveSpeed, x =>
        {
            player.playerData.invincible = false;
            player.playerData.moveSpeed = x;
            player.playerData.playerState = PlayerState.Normal;
            //Debug.Log("�޵�ʧЧ");
        }, 2);
        player.playerData.moveSpeed += 7;
        player.playerData.invincible = true;
        //Debug.Log("ʹ�õ��ߺ� �޵�:"+ player.playerData.invincible);
    }
}

