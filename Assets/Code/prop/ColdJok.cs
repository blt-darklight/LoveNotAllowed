using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdJok : MonoBehaviour, ISceneItem
{
    public bool effectSelf => false;

    public void OnGet(IPlayer player)
    {
        AudioManager.instance.Play("Get");
        Debug.Log("ʹ�õ��� ��Ц��");
        if (!player.playerData.invincible)
        {
           
            GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.moveSpeed, x =>
            {
                player.playerData.moveSpeed = x;
            }, 1);
            player.playerData.moveSpeed /= 2;
            Debug.Log("ʹ�õ��ߺ� �ٶ�:" + player.playerData.moveSpeed);
        }
        else
        {
            Debug.Log("�޵�δ����");
        }
    }
}
