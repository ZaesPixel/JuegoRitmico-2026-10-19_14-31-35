using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesResultados : MonoBehaviour
{
    public string nombreEscenaMenuPrincipal = "MenuPrincipal";
    public string claveAbrirPanelNiveles = "AbrirPanelNiveles";

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAMenuYPanelNiveles()
    {
        Time.timeScale = 1f;
        PlayerPrefs.SetInt(claveAbrirPanelNiveles, 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(nombreEscenaMenuPrincipal);
    }
}
