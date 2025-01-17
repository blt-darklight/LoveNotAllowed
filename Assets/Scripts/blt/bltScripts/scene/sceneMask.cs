using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class sceneMask : MonoBehaviour
{
    // Start is called before the first frame update
    private Image _image;
    public float fadetime;
    private void Awake()
    {
        _image=gameObject.GetComponent<Image>();
    }

    private void Update()
    {
        _image.color-=new Color(0f,0f,0f,Mathf.Lerp(0f,1f,fadetime)*Time.deltaTime);
    }
}
