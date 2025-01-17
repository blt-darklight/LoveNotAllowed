using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class start : MonoBehaviour
{
  public float time=2f;
  public GameObject pannel;
  
  public void StartGame()
  {
    pannel.SetActive(true);
    Invoke("loadScene",time);
  }
  private void loadScene()
  {
    SceneManager.LoadScene(1);
  }
}
