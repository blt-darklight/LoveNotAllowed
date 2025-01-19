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
    [SerializeField] private Vector2 cameraViewOffset = Vector2.zero;
    [SerializeField] private float cameraMoveSpeed = 1;
    private Camera cam;
    //当相机处于跟随位置时，才开始跟随
    private bool readyToFollow = false;
    private float lerpFactor;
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
            //Debug.Log(readyToFollow);
            if(readyToFollow)
            {
                float cameraYMin = CameraConstraint.YMin;
                float cameraYMax = CameraConstraint.YMax;
                //相机跟随目标
                if(transform.position.y > cameraYMin && transform.position.y < cameraYMax){
                    transform.position = 
                    new Vector3(target.position.x + cameraViewOffset.x, target.position.y + cameraViewOffset.y, transform.position.z);
                }
                else
                {
                    readyToFollow = false;
                }
            }
            else
            {
                float dis = Vector2.Distance(new Vector2(transform.position.x,transform.position.y),
                new Vector3(target.position.x + cameraViewOffset.x, target.position.y + cameraViewOffset.y));
                if(dis < 0.1f)
                {
                    readyToFollow = true;
                }
                else
                {
                    transform.position =
                    Vector3.Lerp(transform.position,
                    new Vector3(target.position.x + cameraViewOffset.x, target.position.y + cameraViewOffset.y, transform.position.z),
                    Time.deltaTime * cameraMoveSpeed);
                    //lerpFactor += Time.deltaTime/0.2f; //* cameraMoveSpeed;
                }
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
        if(target!=null && this.target != target)
        {
            this.target = target;
            readyToFollow = false;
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

    public void SetCameraViewOffset(Vector2 offset)
    {
        cameraViewOffset = offset;
    }
}
