using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraConstraint : MonoBehaviour
{
    private static CameraConstraint instance;
    public float yMax;
    public float yMin;
    public static float YMax => instance.yMax;
    public static float YMin => instance.yMin;

    private void Awake() {
        instance = this;
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(-10000, yMax, 0), new Vector3(10000, yMax, 0));
        Gizmos.DrawLine(new Vector3(-10000, yMin, 0), new Vector3(10000, yMin, 0));
    }
}
