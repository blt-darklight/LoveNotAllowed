using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Happly : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 开心");
        player.playerData.moveSpeed *= 5;
    }
}
