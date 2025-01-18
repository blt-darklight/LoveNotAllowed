using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ExclamationPoint : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 感叹");
        player.playerData.moveSpeed *= 10;
        //todo 无视障碍

    }
}
