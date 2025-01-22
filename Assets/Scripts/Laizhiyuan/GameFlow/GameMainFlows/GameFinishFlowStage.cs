using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameFinishFlowStage : AbstractGameFlowStage
{
    float time;
    CameraController pc;
    protected override void OnFlowEnter()
    {
        Debug.Log("进入游戏结束阶段");
    }

    protected override void OnFlowUpdate()
    {
        if(time < 1)
        {
            time += Time.deltaTime;
            if(time >= 1)
            {
                    pc = GameObject.Find(GameMain.winPlayer == "Player01"?"Player01_Camera":"Player02_Camera").GetComponent<CameraController>();
                    pc.SetTarget(GameObject.Find("PlayerTarget").transform);
                    pc.SetCameraViewOffset(new Vector2(0, 3));
                    AudioManager.instance.Stop("MainTheme");
            }
        }
        else
        {
            if(time < 2)
            {
                time += Time.deltaTime;
                if(time >= 2)
                {
                    GameObject.Find("PlayerTarget").GetComponent<Animator>().enabled = true;
                    AudioManager.instance.Play("Win");
				}
            }
            //else
            //{
            //    if(Input.GetKeyDown(KeyCode.R))
            //    {
            //        GameMain.gameEnd = false;
            //        GameMain.winPlayer = "";
            //        GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext();
            //    }
            //}
        }
    }

    protected override void OnFlowExit()
    {
		time = 0;
	}
}
