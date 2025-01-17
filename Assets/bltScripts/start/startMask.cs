using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class startMask : MonoBehaviour
{
    public float fadeTime;

    private Image _img;

    private void Awake()
    {
        _img = GetComponent<Image>();
    }

    // Start is called before the first frame update
  

    // Update is called once per frame
    void Update()
    {
        if (_img.color.a < 1)
        {
            _img.color += new Color(0, 0, 0, Mathf.Lerp(0, 1, fadeTime) * Time.deltaTime);
        }
        
    }
}