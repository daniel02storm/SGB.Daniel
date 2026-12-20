using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public string GameScene;
    public GameObject SettingsPanel;
    public Slider VolumeSlider;

    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        VolumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;
    }
    public void StartGame()
    {
        SceneManager.LoadSceneAsync(GameScene);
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