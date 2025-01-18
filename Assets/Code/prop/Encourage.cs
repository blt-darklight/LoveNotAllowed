using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Encourage : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 烦躁");
        //todo 无敌

    }
}

