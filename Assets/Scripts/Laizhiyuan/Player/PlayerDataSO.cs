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
    public bool invincible;

    public void CopyFrom(PlayerDataSO playerData)
    {
        moveSpeed = playerData.moveSpeed;
        jumpForce = playerData.jumpForce;
        jumpCount = playerData.jumpCount;
        invincible = playerData.invincible;
    }

}
