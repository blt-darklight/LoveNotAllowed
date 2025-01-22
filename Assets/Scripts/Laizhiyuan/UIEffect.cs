using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class UIEffect : MonoBehaviour
{
    public Sprite effectShow;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Effect(IPlayer from,IPlayer to)
    {
        //from.cameraController.GetComponent<Camera>()

        Camera camera = from.cameraController.GetComponent<Camera>();

		transform.position = camera.WorldToScreenPoint((from as PlayerController).transform.position);
        //Debug.Log(transform.position);

        Camera targetCamera = to.cameraController.GetComponent<Camera>();
        Transform target =  (to as PlayerController).transform;
        Vector3 pos = targetCamera.WorldToScreenPoint(target.position);
        DOTween.To(
            ()=>transform.position,
            x=>transform.position = x,
            pos
            ,0.15f).OnComplete(()=>
            {
                Destroy(gameObject);
            });
    }
}
