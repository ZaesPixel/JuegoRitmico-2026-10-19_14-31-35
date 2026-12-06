using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [System.Serializable]
    public struct PasoTutorial
    {
        public float beatActivacion;
        public string tituloPaso;
        [TextArea(3, 6)]
        public string mensajePersonaje;
        public Sprite expresionPersonaje;
        public bool activarFeverAlContinuar;
        public bool esPasoFinal;
    }

    public Conductor conductor;
    public GameObject panelDialogo;
    public Image imagenPersonajeGuia;
    public TMP_Text textoTitulo;
    public TMP_Text textoDialogo;
    public TMP_Text textoContinuar;
    public GameObject botonSalirTutorial;

    public KeyCode teclaContinuar = KeyCode.Return;
    public string escenaSiguiente = "MenuPrincipal";

    public List<PasoTutorial> pasos = new List<PasoTutorial>();

    private int indicePasoActual = 0;
    private bool esperandoConfirmacion = false;
    private bool tutorialTerminado = false;

    void Start()
    {
        if (panelDialogo != null) panelDialogo.SetActive(false);
        if (botonSalirTutorial != null) botonSalirTutorial.SetActive(false);

        if (pasos.Count == 0)
        {
            ConfigurarPasosPorDefecto();
        }
    }

    void Update()
    {
        if (conductor == null) return;

        if (esperandoConfirmacion)
        {
            if (Input.GetKeyDown(teclaContinuar))
            {
                ContinuarTutorial();
            }
            return;
        }

        if (!tutorialTerminado && indicePasoActual < pasos.Count)
        {
            if (conductor.songPositionInBeats >= pasos[indicePasoActual].beatActivacion)
            {
                MostrarPaso(pasos[indicePasoActual]);
            }
        }
    }

    void MostrarPaso(PasoTutorial paso)
    {
        esperandoConfirmacion = true;
        conductor.PausarMusica();

        if (panelDialogo != null) panelDialogo.SetActive(true);
        if (textoTitulo != null) textoTitulo.text = paso.tituloPaso;
        if (textoDialogo != null) textoDialogo.text = paso.mensajePersonaje;
        if (imagenPersonajeGuia != null && paso.expresionPersonaje != null)
        {
            imagenPersonajeGuia.sprite = paso.expresionPersonaje;
        }

        if (paso.esPasoFinal)
        {
            tutorialTerminado = true;
            if (textoContinuar != null) textoContinuar.text = "Presiona ENTER para finalizar";
            if (botonSalirTutorial != null) botonSalirTutorial.SetActive(true);
        }
        else
        {
            if (textoContinuar != null) textoContinuar.text = "Presiona ENTER para continuar...";
        }
    }

    public void ContinuarTutorial()
    {
        PasoTutorial pasoCompletado = pasos[indicePasoActual];

        if (pasoCompletado.esPasoFinal)
        {
            FinalizarTutorial();
            return;
        }

        esperandoConfirmacion = false;
        if (panelDialogo != null) panelDialogo.SetActive(false);

        if (pasoCompletado.activarFeverAlContinuar)
        {
            conductor.feverActual = conductor.feverMaximo;
            conductor.SumarPuntos("PERFECT", 100);
        }

        indicePasoActual++;
        conductor.ReanudarMusica();
    }

    public void FinalizarTutorial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaSiguiente);
    }

    void ConfigurarPasosPorDefecto()
    {
        pasos.Add(new PasoTutorial
        {
            beatActivacion = 4.0f,
            tituloPaso = "1. Controles y Carriles",
            mensajePersonaje = "¡Bienvenido a Beat Busters! El tablero tiene 3 pistas verticales. Presiona FLECHA IZQUIERDA, FLECHA ARRIBA y FLECHA DERECHA justo cuando las unidades crucen la zona inferior.",
            activarFeverAlContinuar = false,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 16.0f,
            tituloPaso = "2. Tipos de Unidades",
            mensajePersonaje = "Cuidado con las unidades especiales:\n• Flecha Normal: 1 golpe.\n• Escudo Azul (Doble Golpe): Presiona 2 veces seguidas la tecla del carril.\n• Cambio de Carril (Magenta): Rebota al carril vecino; prepárate para golpearla de nuevo.",
            activarFeverAlContinuar = false,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 32.0f,
            tituloPaso = "3. Modo Fever y Parry",
            mensajePersonaje = "Cada acierto llena la barra central hasta 300 puntos. Al llenarse, entras en MODO FEVER por 6 segundos: tus puntos valen x2 y aparecen Círculos Dorados de PARRY. ¡Golpéalos con la BARRA ESPACIADORA!",
            activarFeverAlContinuar = true,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 44.0f,
            tituloPaso = "4. Combate contra Jefes",
            mensajePersonaje = "En niveles normales el Parry te protege y da puntos masivos, pero contra los JEFES (como Super Shooter) cada uno tendrá ataques especiales y el Parry servirá para CONTRAATACAR y bajarles vida. ¡Demuestra lo aprendido!",
            activarFeverAlContinuar = false,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 100.0f,
            tituloPaso = "¡Entrenamiento Completado!",
            mensajePersonaje = "¡Excelente ritmo! Ya dominas los 3 carriles, los escudos, el Modo Fever y el contraataque. Estás listo para enfrentar el Mundo 1.",
            activarFeverAlContinuar = false,
            esPasoFinal = true
        });
    }
}
