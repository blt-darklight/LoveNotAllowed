using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeadLine : MonoBehaviour
{
    private static PlayerDeadLine instance;
    public float yPos;
    public static float YPos => instance.yPos;

    private void Awake() {
        instance = this;
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(-10000, yPos, 0), new Vector3(10000, yPos, 0));
    }
}
