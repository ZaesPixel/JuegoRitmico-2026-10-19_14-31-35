using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

public class SelectorPersonaje : MonoBehaviour
{
    public GameObject panelSeleccionPersonajes;
    public GameObject panelNiveles;

    public Image imagenSplashArt;
    public Sprite splashBeatBoy;
    public Sprite splashQuaverQueen;

    public TMP_Text textoNombrePersonaje;
    public TMP_Text textoDificultad;

    private int indiceSeleccionado = 0;

    void OnEnable()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        indiceSeleccionado = Mathf.Clamp(PlayerPrefs.GetInt("PersonajeSeleccionado", 0), 0, 1);
        ActualizarVista();
    }

    void Update()
    {
        if (panelSeleccionPersonajes != null && !panelSeleccionPersonajes.activeInHierarchy)
        {
            return;
        }

        bool izquierda = false;
        bool derecha = false;
        bool confirmar = false;

        if (Keyboard.current != null)
        {
            izquierda = Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame;
            derecha = Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame;
            confirmar = Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame;
        }
        else
        {
            izquierda = Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
            derecha = Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
            confirmar = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
        }

        if (izquierda)
        {
            CambiarPersonaje(-1);
        }
        else if (derecha)
        {
            CambiarPersonaje(1);
        }

        if (confirmar)
        {
            ConfirmarSeleccion();
        }
    }

    public void SiguientePersonaje()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        CambiarPersonaje(1);
    }

    public void AnteriorPersonaje()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        CambiarPersonaje(-1);
    }

    void CambiarPersonaje(int direccion)
    {
        indiceSeleccionado = (indiceSeleccionado + direccion + 2) % 2;
        PlayerPrefs.SetInt("PersonajeSeleccionado", indiceSeleccionado);
        PlayerPrefs.Save();
        ActualizarVista();
    }

    void ActualizarVista()
    {
        if (indiceSeleccionado == 0)
        {
            if (imagenSplashArt != null && splashBeatBoy != null)
            {
                imagenSplashArt.sprite = splashBeatBoy;
            }
            if (textoNombrePersonaje != null) textoNombrePersonaje.text = "BEAT BOY";
            if (textoDificultad != null) textoDificultad.text = "DIFICULTAD: NORMAL";
        }
        else
        {
            if (imagenSplashArt != null && splashQuaverQueen != null)
            {
                imagenSplashArt.sprite = splashQuaverQueen;
            }
            if (textoNombrePersonaje != null) textoNombrePersonaje.text = "QUAVER QUEEN";
            if (textoDificultad != null) textoDificultad.text = "DIFICULTAD: DIFÍCIL";
        }
    }

    public void ConfirmarSeleccion()
    {
        PlayerPrefs.SetInt("PersonajeSeleccionado", indiceSeleccionado);
        PlayerPrefs.Save();

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (panelSeleccionPersonajes != null)
        {
            panelSeleccionPersonajes.SetActive(false);
        }

        if (panelNiveles != null)
        {
            panelNiveles.SetActive(true);
        }
    }
}
