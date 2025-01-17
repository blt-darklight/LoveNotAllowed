using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    public bool isFollow = false;
    //跟随目标
    [SerializeField] private Transform target;
    //相机视野大小
    [SerializeField] private float cameraViewSize = 5;
    //相机视野偏移量
    [SerializeField] private Vector2 cameraViewOffset;
    private Camera cam;
    //当相机处于跟随位置时，才开始跟随
    private bool readyToFollow = false;
    void Start()
    {
        cam = GetComponent<Camera>();
        SetCameraViewSize(cameraViewSize);
        SetTarget(target);
    }

    // Update is called once per frame
    void Update()
    {
        if(isFollow && target != null)
        {
            if(readyToFollow)
            {
                //相机跟随目标
                transform.position = 
                new Vector3(target.position.x + cameraViewOffset.x, target.position.y + cameraViewOffset.y, transform.position.z);
            }
        }
    }

    public void BegingFollow(Transform target)
    {
        isFollow = true;
        SetTarget(target);
    }

    public void StopFollow()
    {
        isFollow = false;
    }

    public void SetTarget(Transform target)
    {
        float dis = Vector3.Distance(transform.position,new Vector3(target.position.x + cameraViewOffset.x, target.position.y + cameraViewOffset.y, transform.position.z));
        if(this.target != target || dis > 0.1f)
        {
            readyToFollow = false;
            this.target = target;
            DOTween.To(()=>transform.position,
            x=>transform.position = x,
            new Vector3(target.position.x + cameraViewOffset.x, target.position.y + cameraViewOffset.y, transform.position.z),
            1f).OnComplete(()=>
            {
                readyToFollow = true;
            });
        }
    }

    public void SetCameraViewSize(float size)
    {
        cameraViewSize = size;
        //缓动调整视野大小
        if(cam.orthographicSize != cameraViewSize)
        {
            DOTween.To(()=>cam.orthographicSize, x=>cam.orthographicSize = x, cameraViewSize, 0.5f).SetEase(Ease.InOutQuad);            
        }
    }
}
