using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameStart : MonoBehaviour
{
    public static bool ReEnter = false;
    public Button startBtn;
    public Button aboutBtn;
    void Start()
    {
        if(!ReEnter)
            GameFlowSystem.Instance.StartGameFlow("MainFlow");
        startBtn.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("GameMain_Copy");
            AudioManager.instance.Play("Click");
        });
		ReEnter = true;
	}

    // Update is called once per frame
    void Update()
    {
        
    }
}
