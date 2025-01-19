using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneSuccessArea : SceneAreaBase
{
    protected override void EnterArea(IPlayer player)
    {
        player.playerData.isStiff = true;
        player.GetAnotherPlayer().playerData.isStiff = true;
        GameMain.gameEnd = true;
        GameFlowSystem.Instance.GetGameFlowGroup("MainFlow").EnterNext();
        GameMain.winPlayer = (player as PlayerController).name;
    }

}
