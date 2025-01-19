using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameMainFlowBuilder : GameFlowRelationshipBuilder
{
    public GameMainFlowBuilder(GameFlowGroup gameFlowGroup) : base(gameFlowGroup)
    {
    }


    public override GameFlowGroup Build()
    {
        //return null;
        return BegingBuild<GameStartFlowState>("MainFlow")
                .Next<GamePlayStartCGFlowState>()
                .Next<GameBeforBegingPlayFlowState>()
                .Next<GamePlayFlowState>()
                .Next<GameFinishFlowStage>()
                .Next<GamePlayEndCGFlowState>()
                .Next<GameStartFlowState>("Restart")
                .EndBuild();
    }

}
