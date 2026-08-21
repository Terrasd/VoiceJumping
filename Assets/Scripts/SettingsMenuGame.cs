using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenuGame : MonoBehaviour
{
    [SerializeField] private SettingsMenu settingsMenu;

    private void Start()
    {
        settingsMenu.Close();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsMenu.isActiveAndEnabled)
            {
                settingsMenu.Close();
            }
            else
            {
                settingsMenu.Open();
            }
        }
    }

    public void OnReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
