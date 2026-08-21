using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenu : MonoBehaviour
{
    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void StartLevel0()
    {
        SceneManager.LoadScene("Test");
    }

    public void StartLevel1()
    {
        SceneManager.LoadScene("Level_1");
    }

    public void StartLevel2()
    {
        SceneManager.LoadScene("Level_2");
    }

    public void StartLevel3()
    {
        SceneManager.LoadScene("Level_3");
    }
}
