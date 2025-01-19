using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameStart : MonoBehaviour
{
    public Button startBtn;
    public Button aboutBtn;
    void Start()
    {
        GameFlowSystem.Instance.StartGameFlow("MainFlow");
        startBtn.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("GameMain_Copy");
            AudioManager.instance.Play("Click");
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
