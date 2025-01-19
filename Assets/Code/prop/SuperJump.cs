using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperJump : MonoBehaviour
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        AudioManager.instance.Play("Get");
         Debug.Log("ʹ�õ��� ������");
         GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.jumpForce, x =>
         {
             player.playerData.jumpForce = x;
         }, 1);
         player.playerData.jumpForce += 10;
         //Debug.Log("ʹ�õ��ߺ� ��Ծ����:" + player.playerData.jumpForce);
    }
}
