using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeWorried : MonoBehaviour, ISceneItem
{
    public bool effectSelf => false;
    public UIEffect uIEffect;
    public void OnGet(IPlayer player)
    {
        Debug.Log("ʹ�õ��� ����");        
         //float distance ;
        //distance = 0;
        //distance = Vector3.Distance((player as PlayerController).transform.position,(player.GetAnotherPlayer() as PlayerController).transform.position);
        AudioManager.instance.Play("Get");
        //Debug.Log("������:"+ distance);
        if (!player.playerData.invincible)
        {
            UIEffect ue = Instantiate(uIEffect.gameObject).GetComponent<UIEffect>();
            ue.transform.SetParent(GameObject.Find("EffectContainer").transform);
            ue.Effect(player.GetAnotherPlayer(),player);
            player.playerData.playerState = PlayerState.SpeedDown;

            GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.moveSpeed, x =>
            {
                player.playerData.moveSpeed = x;
                player.playerData.playerState = PlayerState.Normal;
                //Destroy(ue.gameObject);
            }, 0.5f);
            player.playerData.moveSpeed /= 5;
            //Debug.Log("ʹ�õ��ߺ� ��ֱ:" + player.playerData.isStiff);
        }
        else
        {
            //Debug.Log("�޵л�������δ����");
        }
    }
}
