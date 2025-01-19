using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家接口
/// </summary>
public interface IPlayer
{
    PlayerDataSO dataTemplate { get; }
    PlayerDataSO playerData { get; }

    CameraController cameraController { get; }
}
