using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class GameMain : MonoBehaviour
{
    public Material material;
    private bool waitForConfrim = false;
    // Start is called before the first frame update
    void Start()
    {
        GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext();
    }

    // Update is called once per frame
    void Update()
    {
        if (waitForConfrim)
        {
            if(Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                waitForConfrim = false;
                GameObject.Find("StartCGDirector").GetComponent<PlayableDirector>().Play();
            }
        }
    }

    public void OnOpFinished()
    {
        GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext();
    }

    public void WaitForConfrim()
    {
        GameObject.Find("StartCGDirector").GetComponent<PlayableDirector>().Pause();
        waitForConfrim = true;
    }

    private void OnRenderImage(RenderTexture src, RenderTexture dest) {
        Graphics.Blit(src, dest,material);
    }
}
