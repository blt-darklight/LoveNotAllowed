using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thunder : MonoBehaviour, ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具 打雷");
        //todo 陷入僵直

    }
}
