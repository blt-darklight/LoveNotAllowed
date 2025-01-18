using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdJok : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 冷笑话");
        player.playerData.moveSpeed /= 10;

    }
}
