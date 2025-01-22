using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class GamePlayEndCGFlowState : AbstractGameFlowStage
{
    private float timer = 0;
    protected override void OnFlowEnter()
    {
        Debug.Log("进入End CG");
        GameObject.Find("EndCGDirector").GetComponent<PlayableDirector>().Play();
    }

    protected override void OnFlowUpdate()
    {
        timer += Time.deltaTime;
        if(timer > 5){
            if(Input.GetKeyDown(KeyCode.Space))
            {
                GameMain.winPlayer = "";
                GameMain.gameEnd = false;
                SceneManager.LoadScene("GameStart");
                GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext("Restart");
                timer = 0;
            }
        }
    }

    protected override void OnFlowExit()
    {
        //GameObject.Find("CG").SetActive(false);
    }
}
