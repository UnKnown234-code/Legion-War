using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Scene_manager : MonoBehaviour
{


    #region Level Menu Scene Manager

    public void Lvl1()
    {
        SceneManager.LoadScene(2);

    }
    public void Lvl2()
    {
        SceneManager.LoadScene(3);

    }
    public void Lvl3()
    {
        SceneManager.LoadScene(4);

    }
    public void Lvl4()
    {
        SceneManager.LoadScene(5);

    }
    public void Lvl5()
    {
        SceneManager.LoadScene(6);

    }
    public void Lvl6()
    {
        SceneManager.LoadScene(7);

    }
    public void Lvl7()
    {
        SceneManager.LoadScene(8);

    }
    public void Lvl8()
    {
        SceneManager.LoadScene(9);

    }
    public void Lvl9()
    {
        SceneManager.LoadScene(10);

    }
    public void Lvl10()
    {
        SceneManager.LoadScene(11);

    }
    #endregion

    public void Next_Lvl()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void Retry_Lvl()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void MainInterface()
    {
        SceneManager.LoadScene(0);
    }

    public void LvlMenu()
    {
        SceneManager.LoadScene(1);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
