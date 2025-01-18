using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeWorried : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 烦恼");

         float distance ;
        distance = 0;
        //distance = Vector3.Distance((player as PlayerController).transform.position,(player.GetAnotherPlayer() as PlayerController).transform.position);

        Debug.Log("玩家相距:"+ distance);
        if (!player.playerData.invincible && distance < 100)
        {
            GameTimerTool.Instance.MakeTimer(() => player.playerData.moveSpeed, x =>
            {
                player.playerData.isStiff = false;
            }, 1);
            player.playerData.isStiff = true;
            Debug.Log("使用道具后 僵直:" + player.playerData.isStiff);
        }
        else
        {
            Debug.Log("无敌或距离过大未触发");
        }


    }

 
    

}
