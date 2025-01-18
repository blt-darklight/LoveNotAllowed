using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneItemTest : MonoBehaviour,ISceneItem
{
    public bool effectSelf => true;

    public void OnGet(IPlayer player)
    {
        Debug.Log("使用道具");
        
    }
}
