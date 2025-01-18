using System.Collections;
using System.Collections.Generic;
using BrunoMikoski.AnimationSequencer;
using UnityEngine;
using UnityEngine.Playables;

public class GameMain : MonoBehaviour
{
    public static bool gameEnd = false;
    public static string winPlayer = "";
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

    public void ShowWinner()
    {
        GameObject winner = GameObject.Find(GameMain.winPlayer == "Player01"?"Op2Red":"Op2Yellow");
        winner.GetComponent<AnimationSequencerController>().Play();
    }
}
