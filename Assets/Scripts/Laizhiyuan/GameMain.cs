using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameMain : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnOpFinished()
    {
        GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext();
    }
}
