using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeFidgety : MonoBehaviour, ISceneItem
{
    public bool effectSelf => false;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 烦躁");
        //todo 混乱控制

    }
}

