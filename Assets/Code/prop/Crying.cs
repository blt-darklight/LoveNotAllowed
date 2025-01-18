using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crying : MonoBehaviour, ISceneItem
{
    public bool effectSelf => false;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 哭泣");
        // todo 遮挡对方视野

    }
}
