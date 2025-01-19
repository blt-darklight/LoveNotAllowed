using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SceneMovingGround : MonoBehaviour
{
    public Orientation orientation = Orientation.Horizontal;
    private Vector3 initPosition;
    private int face = 1;
    [SerializeField] private float speed = 1;
    [SerializeField] private float leftOrUpBound;
    [SerializeField] private float rightOrButtonBound;
    private void Start() {
        initPosition = transform.position;
    }
    private void Update() {
        if(GameMain.gameEnd) return;
        if(orientation == Orientation.Horizontal)
        {
            transform.position += Vector3.right * speed * Time.deltaTime * face;
            if(transform.position.x < initPosition.x - leftOrUpBound)
            {
                face = 1;
            }
            if(transform.position.x > initPosition.x + rightOrButtonBound)
            {
                face = -1;
            }
        }
        else
        {
            transform.position += Vector3.up * speed * Time.deltaTime * face;
            if(transform.position.y < initPosition.y - rightOrButtonBound)
            {
                face = 1;
            }
            if(transform.position.y > initPosition.y + leftOrUpBound)
            {
                face = -1;
            }
        }
    }
    // private void OnDrawGizmos() {
    //     Vector3 pos = Vector3.zero;
    //     if(!EditorApplication.isPlaying)
    //     {
    //         pos = transform.position;
    //     }
    //     else
    //     {
    //         pos = initPosition;
    //     }
    //     Gizmos.color = Color.red;
    //     if(orientation == Orientation.Horizontal){
    //         Vector3 left = transform.position + Vector3.left * leftOrUpBound;
    //         Gizmos.DrawLine(left + Vector3.down * 10,left + Vector3.up * 10);
    //         Vector3 right = transform.position + Vector3.right * rightOrButtonBound;
    //         Gizmos.DrawLine(right + Vector3.down * 10,right + Vector3.up * 10);
    //     }
    //     else
    //     {
    //         Vector3 up = transform.position + Vector3.up * leftOrUpBound;
    //         Gizmos.DrawLine(up + Vector3.left * 10,up + Vector3.right * 10);
    //         Vector3 down = transform.position + Vector3.down * rightOrButtonBound;
    //         Gizmos.DrawLine(down + Vector3.left * 10,down + Vector3.right * 10);
    //     }
    // }
}
public enum Orientation
{
    [InspectorName("水平")]
    Horizontal = 0,
    [InspectorName("垂直")]
    Vertical
}
