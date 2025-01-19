using System.Collections;
using System.Collections.Generic;
using BrunoMikoski.AnimationSequencer;
using UnityEngine;
using UnityEngine.Playables;

public class GameMain : MonoBehaviour
{
    public GameObject background;
    public static bool gameEnd = false;
    public static string winPlayer = "";
    private bool waitForConfrim = false;
    private bool Player01Confirm = false;
    private bool Player02Confirm = false;
    private float waitTimer = 0;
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
            if(Input.GetKeyDown(KeyCode.W) && Player01Confirm == false)
            {
                Player01Confirm = true;
                GameObject.Find("EnterTips01_Pressed").GetComponent<AnimationSequencerController>().Play();
                GameObject.Find("EnterTips01").SetActive(false);
            }
            if(Input.GetKeyDown(KeyCode.UpArrow) && Player02Confirm == false)
            {
                Player02Confirm = true;
                GameObject.Find("EnterTips02_Pressed").GetComponent<AnimationSequencerController>().Play();
                GameObject.Find("EnterTips02").SetActive(false);
            }
            if(Player01Confirm && Player02Confirm)
            {
                waitTimer += Time.deltaTime;
                if(waitTimer > 1f)
                {
                    GameObject.Find("StartCGDirector").GetComponent<PlayableDirector>().Play();
                    waitForConfrim = false;
                }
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
    public void BackgroundFade()
    {
        background.GetComponent<AnimationSequencerController>().Play();
    }
}
