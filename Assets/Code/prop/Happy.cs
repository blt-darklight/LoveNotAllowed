using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Happly : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        AudioManager.instance.Play("Get");
        Debug.Log("ʹ�õ��� ����");
        player.playerData.playerState = PlayerState.SpeedUp;
        GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.moveSpeed, x =>
        {
            player.playerData.playerState = PlayerState.Normal;
            player.playerData.moveSpeed = x;
        }, 1);
        player.playerData.moveSpeed += 10;
        Debug.Log("ʹ�õ��ߺ� �ƶ�:" + player.playerData.moveSpeed);
    }
}
