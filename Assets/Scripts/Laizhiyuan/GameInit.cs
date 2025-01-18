using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameInit : MonoBehaviour
{
    public Text logoTxt;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {   
    }

    // Update is called once per frame
    void Update()
    {
        if(logoTxt.color.a < 1 && timer < 1)
        {
            logoTxt.color = new Color(1,1,1,logoTxt.color.a + Time.deltaTime) ;
        }
        else
        {
            if(timer < 1)
            {
                timer += Time.deltaTime;
            }
            else
            {
                logoTxt.color = new Color(1,1,1,logoTxt.color.a - Time.deltaTime) ;
                if(logoTxt.color.a <= 0)
                {
                    SceneManager.LoadScene("GameStart",LoadSceneMode.Single);
                }
            }
        }
    }
}
