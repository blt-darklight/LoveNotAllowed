using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiSegmentJump : MonoBehaviour
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具：多段跳");

         GameTimerTool.Instance.MakeTimer(() => player.playerData.jumpCount, x =>
            {
                player.playerData.jumpCount = x;
            }, 4);
         player.playerData.jumpCount = 4;
         Debug.Log("使用道具后 跳跃次数:" + player.playerData.jumpCount);
 
    }
}
