using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu")]
    public GameObject pauseMenu;

    [Header("Player")]
    public PlayerAttack playerAttack;

    [Header("Volume Sliders")]
    public Slider musicSlider;
    public Slider masterSlider;

    private bool isPaused = false;

    void Start()
    {
        pauseMenu.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (playerAttack != null)
        {
            playerAttack.enabled = true;
        }

        if (musicSlider != null)
        {
            musicSlider.value = 1f;
            SetMusicVolume(1f);
        }

        if (masterSlider != null)
        {
            masterSlider.value = 1f;
            SetMasterVolume(1f);
        }
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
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
        isPaused = true;

        Time.timeScale = 0f;

        if (playerAttack != null)
        {
            playerAttack.enabled = false;
        }

        pauseMenu.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (RhythmHandler.Instance != null)
        {
            RhythmHandler.Instance.SetMusicPaused(true);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;

        Time.timeScale = 1f;

        if (playerAttack != null)
        {
            playerAttack.enabled = true;
        }

        pauseMenu.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (RhythmHandler.Instance != null)
        {
            RhythmHandler.Instance.SetMusicPaused(false);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (RhythmHandler.Instance != null)
        {
            RhythmHandler.Instance.StopMusic();
        }

        SceneManager.LoadScene("LariTest1");
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        if (RhythmHandler.Instance != null)
        {
            RhythmHandler.Instance.StopMusic();
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }

    public void SetMusicVolume(float volume)
    {
        if (RhythmHandler.Instance != null)
        {
            RhythmHandler.Instance.SetMusicVolume(volume);
        }
    }

    public void SetMasterVolume(float volume)
    {
        if (RhythmHandler.Instance != null)
        {
            RhythmHandler.Instance.SetMasterVolume(volume);
        }
    }
}