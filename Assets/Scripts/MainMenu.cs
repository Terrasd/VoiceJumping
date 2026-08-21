using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SettingsMenu settingsMenu;
    [SerializeField] private LevelMenu levelsMenu;

    private void Start()
    {
        settingsMenu.Close();
        levelsMenu.Close();
    }

    public void StartGame()
    {
        settingsMenu.Close();
        levelsMenu.Open();
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OnOpenSettings()
    {
        settingsMenu.Open();
    }

    public void OnCloseSettings()
    {
        settingsMenu.Close();
    }

    public void OnOpenLevels()
    {
        levelsMenu.Open();
    }

    public void OnCloseLevels()
    {
        levelsMenu.Close();
    }

    // open level functions
    public void Level0()
    {
        levelsMenu.StartLevel0();
        levelsMenu.Close();
    }
    public void Level1()
    {
        levelsMenu.StartLevel1();
        levelsMenu.Close();
    }
    public void Level2()
    {
        levelsMenu.StartLevel2();
        levelsMenu.Close();
    }
    public void Level3()
    {
        levelsMenu.StartLevel3();
        levelsMenu.Close();
    }
}
