using UnityEngine;

public class AbrirPanelNivelesAlCargar : MonoBehaviour
{
    public GameObject panelNiveles;
    public GameObject[] otrosPanelesParaOcultar;
    public string claveAbrirPanelNiveles = "AbrirPanelNiveles";

    void Start()
    {
        if (PlayerPrefs.GetInt(claveAbrirPanelNiveles, 0) == 1)
        {
            PlayerPrefs.SetInt(claveAbrirPanelNiveles, 0);
            PlayerPrefs.Save();

            if (otrosPanelesParaOcultar != null)
            {
                foreach (GameObject panel in otrosPanelesParaOcultar)
                {
                    if (panel != null) panel.SetActive(false);
                }
            }

            if (panelNiveles != null)
            {
                panelNiveles.SetActive(true);
            }
        }
    }
}
