using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiSegmentJump : MonoBehaviour
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        AudioManager.instance.Play("Get");
        Debug.Log("ʹ�õ��� �����");
        GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.jumpCount, x =>
        {
            player.playerData.jumpCount = x;
        }, 3);
        player.playerData.jumpCount = 4;
    }
}
