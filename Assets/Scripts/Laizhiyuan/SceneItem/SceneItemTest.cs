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

    // Start is called before the first frame update

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
