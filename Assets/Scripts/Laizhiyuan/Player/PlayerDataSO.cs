using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "ScriptableObjects/PlayerDataSO", order = 1)]
public class PlayerDataSO : ScriptableObject
{
    public float moveSpeed;
    public float jumpForce;
    public int jumpCount;
    /// <summary>
    /// 无敌
    /// </summary>
    public bool invincible;
    /// <summary>
    /// 僵直
    /// </summary>
    public bool isStiff;
    /// <summary>
    /// 是否是重新开始
    /// </summary>
    public bool isRestart;
    public PlayerState playerState;
    public void CopyFrom(PlayerDataSO playerData)
    {
        moveSpeed = playerData.moveSpeed;
        jumpForce = playerData.jumpForce;
        jumpCount = playerData.jumpCount;
        invincible = playerData.invincible;
        isStiff = playerData.isStiff;
        isRestart = playerData.isRestart;
        playerState = playerData.playerState;
    }
}
