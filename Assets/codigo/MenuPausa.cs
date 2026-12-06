using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public AudioSource musicSource;
    public Conductor conductor;
    public string nombreEscenaMenuPrincipal = "MenuPrincipal";
    public string claveAbrirPanelNiveles = "AbrirPanelNiveles";

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        Time.timeScale = 1f;
        isPaused = false;

        if (musicSource != null) musicSource.UnPause();
        if (conductor != null) conductor.ReanudarMusica();
    }

    public void Pause()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
        }
        Time.timeScale = 0f;
        isPaused = true;

        if (musicSource != null) musicSource.Pause();
        if (conductor != null) conductor.PausarMusica();
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SalirAlMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        PlayerPrefs.SetInt(claveAbrirPanelNiveles, 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(nombreEscenaMenuPrincipal);
    }
}
