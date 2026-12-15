using UnityEngine;
using UnityEngine.SceneManagement;
using Granny3OSP.UI;

public class Paused : MonoBehaviour
{
    public GameObject pauseMenu;
    public static bool IsPaused;
    public string PlayerPrefsTest = "Volume";
    public PlayerStatus PlayerStatus;
    public AudioSource ClickSound;
    public PlayerStatus PS;
    public AudioSource[] AudiosAffected;
    public GameObject KeyBindMenu;
    public GameObject ResMenu;
    public GameObject EscMenu;
    public GameObject MenuData;
    public HandleObjects OM;
    public GameObject SeedSysMain;
    public GameObject SeedSysExtras;
    public GameObject SeedSys11;
    public GameObject SeedSys10;

    private void Start()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        float vol = PlayerPrefs.GetFloat(GameSettingsKeys.Volume, 0.8f);
        AudioListener.volume = vol;

        if (GameHUDController.Instance != null)
        {
            GameHUDController.Instance.PausedRef = this;
            GameHUDController.Instance.BindUI();
            GameHUDController.Instance.SetPauseMenuVisible(false);
        }
    }

    private void Update()
    {
        if (PlayerStatus != null && (PlayerStatus.Killed || PlayerStatus.IsJumpscared))
            return;

        if (!IsPaused && Input.GetKeyDown(KeyCode.V))
        {
            GameHUDController.Instance?.ToggleStandaloneGameInfo();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
            {
                if (GameHUDController.Instance != null && GameHUDController.Instance.IsSubModalOpen())
                    GameHUDController.Instance.BackToPauseFromSubModal();
                else
                    ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (AudiosAffected != null)
        {
            foreach (var a in AudiosAffected)
                if (a != null) a.Pause();
        }

        GameHUDController.Instance?.SetPauseMenuVisible(true);
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (AudiosAffected != null)
        {
            foreach (var a in AudiosAffected)
                if (a != null) a.UnPause();
        }

        GameHUDController.Instance?.SetPauseMenuVisible(false);
    }

    public void GoToMainMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayerPrefs.Save();
        SceneManager.LoadScene("Menu");
    }

    public void RestartP()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SensitivitySlider()
    {
        float sens = PlayerPrefs.GetFloat(GameSettingsKeys.Sensitivity, 2f);
        var look = FindFirstObjectByType<PlayerLook>();
        if (look != null)
            look.SetSensitivity(sens);
    }
}
