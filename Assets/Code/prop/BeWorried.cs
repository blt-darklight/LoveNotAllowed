using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeWorried : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 烦恼");
        // todo 使对方陷入一定时间的僵直

    }
}
