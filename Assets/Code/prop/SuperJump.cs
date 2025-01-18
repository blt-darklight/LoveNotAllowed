using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperJump : MonoBehaviour
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
         Debug.Log("使用道具 超级跳");
         GameTimerTool.Instance.MakeTimer(() => player.playerData.jumpForce, x =>
         {
             player.playerData.jumpForce = x;
         }, 1);
         player.playerData.jumpForce += 10;
         //Debug.Log("使用道具后 跳跃距离:" + player.playerData.jumpForce);
    }
}
