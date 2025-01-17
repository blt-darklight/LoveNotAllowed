using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class check : MonoBehaviour
{
  public GameObject menu;
  [SerializeField] private bool menuKeys = true;


  private void Update()
  {
    if (menuKeys)
    {
      if (Input.GetKeyDown(KeyCode.Escape))
      {
        menu.SetActive(true);
        Time.timeScale = 0;
        menuKeys = false;
      }
    }
    else if (Input.GetKeyDown(KeyCode.Escape))
    {
      menu.SetActive(false);
      Time.timeScale = 1;
      menuKeys = true;
    }
  }

  public void continueGame()
  {
    menu.SetActive(false);
    Time.timeScale = 1;
    menuKeys = true;
  }

  public void restartGame()
  {
    SceneManager.LoadScene(1);
    Time.timeScale = 1;
  }

  public void exitGame()
  {
    Application.Quit();
  }
}
