using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public enum State {Playing, Won, Lost}
public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI StatusText;
    public static GameManager Instance;
    public State GameState = State.Playing;
    public PlayerController Player;
    public GameObject RestartButton;
    public GameObject MenuButton;
    public string StartMenu;
    public GameObject PausePanel;
    public GameObject SettingsPanel;
    public Toggle FullscreenToggle;
    public Slider VolumeSlider;
    private float playTime;
    public GameObject NextLevelButton;
    public string NextLevel;
    private bool isPaused;
    private List<Danger> allDangers = new List<Danger>();
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        Player.Died += Lose;
        allDangers.AddRange(FindObjectsByType<Danger>(FindObjectsSortMode.None));

        if (StatusText != null)
            StatusText.text = "Find the coin!";
        
        RestartButton.SetActive(false);
        MenuButton.SetActive(false);
        PausePanel.SetActive(false);
        Time.timeScale = 1f;
        SettingsPanel.SetActive(false);
        VolumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
        FullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 0) == 1;

        if (NextLevelButton != null)
            NextLevelButton.SetActive(false);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SettingsPanel.activeSelf)
                CloseSettings();
            else if (isPaused)
                Resume();
            else
                Pause();
        }
        if (GameState == State.Playing)
            playTime += Time.deltaTime;

        if (GameState != State.Playing && Input.GetKeyDown(KeyCode.R))
            Restart();
    }
    public void Win()
    {
        if (GameState != State.Playing) return;
        GameState = State.Won;
        StopDangers();
        AudioManager.Instance.WinPlay();

        if (StatusText != null)
            StatusText.text = "You did it!\nTime: " + playTime.ToString("F1") + "s";

        RestartButton.SetActive(true);
        MenuButton.SetActive(true);

        if (NextLevelButton != null && !string.IsNullOrEmpty(NextLevel))
            NextLevelButton.SetActive(true);
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Lose()
    {
        if (GameState != State.Playing) return;
        GameState = State.Lost;
        StopDangers();
        StatusText.text = "Game over!";
        Debug.Log("Defeat");
        RestartButton.SetActive(true);
        MenuButton.SetActive(true);
    }
    public void Pause()
    {
        if (GameState != State.Playing) return;
        isPaused = true;
        Time.timeScale = 0f;
        PausePanel.SetActive(true);
    }

    public void GoNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(NextLevel);
    }
    
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        PausePanel.SetActive(false);
        SettingsPanel.SetActive(false);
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

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
    }

    public void GoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(StartMenu);
    }
    void StopDangers()
    {
        foreach (Danger danger in allDangers)
        {
            if (danger != null)
                danger.enabled = false;
        }
    }
}
