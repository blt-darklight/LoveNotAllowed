using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thunder : MonoBehaviour, ISceneItem
{
    public bool effectSelf => false;
    public UIEffect uIEffect;

    public void OnGet(IPlayer player)
    {
        AudioManager.instance.Play("Get");
        Debug.Log("ʹ�õ��� ����");
        if (!player.playerData.invincible) {
            UIEffect ue = Instantiate(uIEffect.gameObject).GetComponent<UIEffect>();
            ue.transform.SetParent(GameObject.Find("EffectContainer").transform);
            ue.Effect(player.GetAnotherPlayer(),player);
            player.playerData.playerState = PlayerState.Stiff;
            GameTimerTool.Instance.MakeTimer(() => player.dataTemplate.moveSpeed, x =>
            {
                player.playerData.isStiff = false;
                player.playerData.playerState = PlayerState.Normal;
                //Destroy(ue.gameObject);
            }, 0.5f);
            player.playerData.isStiff = true;
            //Debug.Log("ʹ�õ��ߺ� ��ֱ:" + player.playerData.isStiff);
        }
        else
        {
            //Debug.Log("�޵�δ����");
        }
    }
}
