using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu; // Assign your PauseMenu panel in the Inspector
    private bool isPaused = false;

    public GameObject HP;
    public GameObject Ammo;
    public GameObject Score;
    public GameObject RoundNr;
    public GameObject Gun1;
    public GameObject Gun2;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();


        }

        if (isPaused && Time.timeScale != 0f)
            Time.timeScale = 0f;
        if (!isPaused && Time.timeScale != 1f)
            Time.timeScale = 1f;
        if (Input.mousePresent && Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pauseMenu.SetActive(true);
        Time.timeScale = 0f; // Stop the game

        HP.SetActive(false);
        Ammo.SetActive(false);
        Score.SetActive(false);
        RoundNr.SetActive(false);
        Gun1.SetActive(false);
        Gun2.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f; // Resume the game

        HP.SetActive(true);
        Ammo.SetActive(true);
        Score.SetActive(true);
        RoundNr.SetActive(true);
        Gun1.SetActive(true);
        Gun2.SetActive(true);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Reset time scale before switching scenes
        SceneManager.LoadSceneAsync(1); // Change "MainMenu" to your scene name
    }
}
