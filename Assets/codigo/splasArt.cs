using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class DatosPersonajeSplash
{
    public string nombrePersonaje;
    public Sprite splashArt;
}

public class SelectorPersonajeSplash : MonoBehaviour
{
    public Image imagenSplashArt;
    public TMP_Text textoNombrePersonaje;
    public DatosPersonajeSplash[] personajes;
    public int indiceInicial = 0;
    public string clavePlayerPrefs = "PersonajeSeleccionadoIndex";

    private int indiceActual = 0;

    void Start()
    {
        if (personajes == null || personajes.Length == 0) return;

        indiceActual = Mathf.Clamp(PlayerPrefs.GetInt(clavePlayerPrefs, indiceInicial), 0, personajes.Length - 1);
        ActualizarSplashArt();
    }

    public void SiguientePersonaje()
    {
        if (personajes == null || personajes.Length == 0) return;
        indiceActual = (indiceActual + 1) % personajes.Length;
        GuardarYActualizar();
    }

    public void AnteriorPersonaje()
    {
        if (personajes == null || personajes.Length == 0) return;
        indiceActual = (indiceActual - 1 + personajes.Length) % personajes.Length;
        GuardarYActualizar();
    }

    public void SeleccionarIndice(int nuevoIndice)
    {
        if (personajes == null || personajes.Length == 0) return;
        indiceActual = Mathf.Clamp(nuevoIndice, 0, personajes.Length - 1);
        GuardarYActualizar();
    }

    void GuardarYActualizar()
    {
        PlayerPrefs.SetInt(clavePlayerPrefs, indiceActual);
        PlayerPrefs.Save();
        ActualizarSplashArt();
    }

    void ActualizarSplashArt()
    {
        DatosPersonajeSplash actual = personajes[indiceActual];
        if (imagenSplashArt != null && actual != null && actual.splashArt != null)
        {
            imagenSplashArt.sprite = actual.splashArt;
        }
        if (textoNombrePersonaje != null && actual != null)
        {
            textoNombrePersonaje.text = actual.nombrePersonaje;
        }
    }
}
