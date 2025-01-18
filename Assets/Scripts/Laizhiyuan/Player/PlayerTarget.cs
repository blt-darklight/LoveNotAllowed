using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTarget : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayEndOp()
    {
        GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext();
        GetComponent<Animator>().enabled = false;
    }
}
