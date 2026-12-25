using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public string GameScene;
    public GameObject SettingsPanel;
    public Slider VolumeSlider;
    public Toggle FullscreenToggle;
    public Toggle AssistToggle;

    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        VolumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;
        bool savedFullscreen = PlayerPrefs.GetInt("Fullscreen", 0) == 1;
        FullscreenToggle.isOn = savedFullscreen;
        Screen.fullScreen = savedFullscreen;
        AssistToggle.isOn = PlayerPrefs.GetInt("Assist", 0) == 1;
    }
    public void StartGame()
    {
        SceneManager.LoadSceneAsync(GameScene);
    }
    public void StartTutorial()
    {
        SceneManager.LoadSceneAsync("Tutorial");
    }
    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
    }
    public void SetAssist(bool value)
    {
        PlayerPrefs.SetInt("Assist", value ? 1 : 0);
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void OpenSettings()
    {
        SettingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        SettingsPanel.SetActive(false);
    }
    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }
}