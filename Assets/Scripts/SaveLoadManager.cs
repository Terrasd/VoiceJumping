using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SaveLoadManager : MonoBehaviour
{
    [SerializeField] private Dropdown micDropdown;
    [SerializeField] private Slider musicVolume;

    private AudioSource audioSource;

    private void Start()
    {
        micDropdown.onValueChanged.AddListener(OnMicChanged);
        musicVolume.onValueChanged.AddListener(OnMusicVolumeChanged);
        LoadSettings();
    }

    private void OnMicChanged(int index)
    {
        string selectedMic = micDropdown.options[index].text;
        PlayerPrefs.SetString("SelectedMic", selectedMic);
        PlayerPrefs.Save();
    }

    private void OnMusicVolumeChanged(float volume)
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.SetVolume(volume);

        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        if (PlayerPrefs.HasKey("SelectedMic"))
        {
            string savedMic = PlayerPrefs.GetString("SelectedMic");
            for (int i = 0; i < micDropdown.options.Count; i++)
            {
                if (micDropdown.options[i].text == savedMic)
                {
                    micDropdown.value = i;
                    break;
                }
            }
        }
        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            float savedVolume = PlayerPrefs.GetFloat("MusicVolume");
            musicVolume.SetValueWithoutNotify(savedVolume);

            if (MusicManager.Instance != null)
                MusicManager.Instance.SetVolume(savedVolume);
        }
    }
}
