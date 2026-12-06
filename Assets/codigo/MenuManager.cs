using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject[] todasLasPantallas;

    public void CambiarPantalla(GameObject pantallaDestino)
    {
        foreach (GameObject pantalla in todasLasPantallas)
        {
            pantalla.SetActive(false);
        }
        pantallaDestino.SetActive(true);
    }

    public void CargarEscenaGameplay(string nombreEscenaNivel)
    {
        SceneManager.LoadScene(nombreEscenaNivel);
    }

    public void SalirAlEscritorio()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
