using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ConductorTutorial : MonoBehaviour
{
    [System.Serializable]
    public struct PasoTutorial
    {
        public float beatActivacion;
        public string tituloPaso;
        [TextArea(3, 6)]
        public string mensajePersonaje;
        public Sprite expresionPersonaje;
        public int fasePractica;
        public bool esPasoFinal;
    }

    [System.Serializable]
    public struct Note
    {
        public float targetBeat;
        public int laneIndex;
        public TipoNota tipo;
    }

    public float bpm = 100f;
    public float secPerBeat;
    public float songPosition;
    public float songPositionInBeats;
    public float dspSongTime;
    public AudioSource musicSource;
    public float beatsAdvance = 4f;
    public float offset = 0f;
    public float musicStartDelay = 2f;

    public bool isPaused = false;
    private double pauseBeginTime;

    public TextAsset mapaTutorial;
    public List<Note> mapNotes = new List<Note>();
    public int currentNoteIndex = 0;

    public GameObject notePrefab;
    public GameObject prefabCambioCarril;
    public GameObject prefabDobleGolpe;
    public GameObject prefabParryFever;

    public Transform[] spawnPoints;
    public Transform[] hitZones;

    public int puntuacion = 0;
    public int combo = 0;
    public TMP_Text textoPuntos;
    public TMP_Text textoCombo;
    public TMP_Text textoCalificacion;

    public Slider barraFever;
    public TMP_Text textoFever;
    public float feverActual = 0f;
    public float feverMaximo = 300f;
    public float duracionFever = 6f;
    public float cargaPerfect = 10f;
    public float cargaGreat = 5f;
    public bool enFever = false;
    private float tiempoRestanteFever = 0f;

    public GameObject panelDialogo;
    public Image imagenPersonajeGuia;
    public TMP_Text textoTitulo;
    public TMP_Text textoDialogo;
    public TMP_Text textoContinuar;
    public KeyCode teclaContinuar = KeyCode.Return;
    public string escenaSiguiente = "MenuPrincipal";

    public GameObject objetoBossTutorial;
    public Slider barraVidaBoss;
    public int vidaMaximaBoss = 3;
    private int vidaActualBoss;
    private bool combateBossActivo = false;
    private bool cancionIniciada = false;

    public List<PasoTutorial> pasos = new List<PasoTutorial>();
    private int indicePasoActual = 0;
    private bool esperandoConfirmacion = false;
    private bool tutorialTerminado = false;

    void Start()
    {
        secPerBeat = 60f / bpm;
        CargarMapaOsu();
        dspSongTime = (float)AudioSettings.dspTime + musicStartDelay;
        musicSource.PlayScheduled(dspSongTime);

        if (barraFever != null)
        {
            barraFever.maxValue = feverMaximo;
            barraFever.value = 0f;
        }

        if (textoFever != null) textoFever.text = "";
        if (panelDialogo != null) panelDialogo.SetActive(false);
        if (objetoBossTutorial != null) objetoBossTutorial.SetActive(false);

        vidaActualBoss = vidaMaximaBoss;
        if (barraVidaBoss != null)
        {
            barraVidaBoss.maxValue = vidaMaximaBoss;
            barraVidaBoss.value = vidaActualBoss;
            barraVidaBoss.gameObject.SetActive(false);
        }

        if (pasos.Count == 0)
        {
            ConfigurarPasosPorDefecto();
        }

        ActualizarUI("", Color.white);
    }

    void CargarMapaOsu()
    {
        mapNotes.Clear();
        if (mapaTutorial == null) return;

        string[] lineas = mapaTutorial.text.Split('\n');
        bool leyendoNotas = false;
        int contadorNotas = 0;

        foreach (string linea in lineas)
        {
            if (linea.Trim() == "[HitObjects]")
            {
                leyendoNotas = true;
                continue;
            }

            if (leyendoNotas && !string.IsNullOrWhiteSpace(linea))
            {
                string[] datos = linea.Split(',');
                if (datos.Length >= 3)
                {
                    contadorNotas++;
                    float x = float.Parse(datos[0]);
                    int carril = 0;
                    if (x > 170f) carril = 1;
                    if (x > 341f) carril = 2;

                    float tiempoEnSegundos = float.Parse(datos[2]) / 1000f;
                    float beatExacto = tiempoEnSegundos / secPerBeat;

                    TipoNota tipoAsignado = TipoNota.Normal;
                    if (contadorNotas == 4) tipoAsignado = TipoNota.DobleGolpe;
                    else if (contadorNotas == 5) tipoAsignado = TipoNota.CambioCarril;
                    else if (contadorNotas == 6) tipoAsignado = TipoNota.ParryFever;
                    else if (contadorNotas > 6)
                    {
                        if (contadorNotas % 4 == 0) tipoAsignado = TipoNota.DobleGolpe;
                        else if (contadorNotas % 5 == 0) tipoAsignado = TipoNota.CambioCarril;
                    }

                    mapNotes.Add(new Note { targetBeat = beatExacto, laneIndex = carril, tipo = tipoAsignado });
                }
            }
        }
    }

    void Update()
    {
        if (esperandoConfirmacion)
        {
            if (Input.GetKeyDown(teclaContinuar))
            {
                ContinuarTutorial();
            }
            return;
        }

        if (!isPaused)
        {
            songPosition = (float)(AudioSettings.dspTime - dspSongTime) - offset;
            songPositionInBeats = songPosition / secPerBeat;

            if (musicSource.isPlaying)
            {
                cancionIniciada = true;
            }

            if (currentNoteIndex < mapNotes.Count)
            {
                if (mapNotes[currentNoteIndex].targetBeat < songPositionInBeats + beatsAdvance)
                {
                    TipoNota tipoFinal = combateBossActivo ? TipoNota.ParryFever : mapNotes[currentNoteIndex].tipo;
                    SpawnNote(mapNotes[currentNoteIndex].laneIndex, mapNotes[currentNoteIndex].targetBeat, tipoFinal);
                    currentNoteIndex++;
                }
            }
        }

        if (!tutorialTerminado && indicePasoActual < pasos.Count)
        {
            if (!pasos[indicePasoActual].esPasoFinal && songPositionInBeats >= pasos[indicePasoActual].beatActivacion)
            {
                MostrarPaso(pasos[indicePasoActual]);
            }
        }

        if (!tutorialTerminado && !isPaused && cancionIniciada && !musicSource.isPlaying)
        {
            indicePasoActual = pasos.Count - 1;
            MostrarPaso(pasos[indicePasoActual]);
        }

        if (enFever)
        {
            if (combateBossActivo)
            {
                tiempoRestanteFever = duracionFever;
                feverActual = feverMaximo;
            }
            else
            {
                tiempoRestanteFever -= Time.deltaTime;
                feverActual = (tiempoRestanteFever / duracionFever) * feverMaximo;

                if (barraFever != null) barraFever.value = feverActual;

                if (tiempoRestanteFever <= 0f)
                {
                    DesactivarFever();
                }
            }
        }
    }

    void MostrarPaso(PasoTutorial paso)
    {
        esperandoConfirmacion = true;
        PausarMusica();

        if (panelDialogo != null) panelDialogo.SetActive(true);
        if (textoTitulo != null) textoTitulo.text = paso.tituloPaso;
        if (textoDialogo != null) textoDialogo.text = paso.mensajePersonaje;

        if (imagenPersonajeGuia != null && paso.expresionPersonaje != null)
        {
            imagenPersonajeGuia.sprite = paso.expresionPersonaje;
        }

        if (paso.fasePractica == 4)
        {
            vidaActualBoss = vidaMaximaBoss;
            if (objetoBossTutorial != null) objetoBossTutorial.SetActive(true);
            if (barraVidaBoss != null)
            {
                barraVidaBoss.gameObject.SetActive(true);
                barraVidaBoss.maxValue = vidaMaximaBoss;
                barraVidaBoss.value = vidaActualBoss;
            }
        }

        if (paso.esPasoFinal)
        {
            tutorialTerminado = true;
            if (textoContinuar != null) textoContinuar.text = "Presiona ENTER para volver al menú";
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
            Time.timeScale = 1f;
            SceneManager.LoadScene(escenaSiguiente);
            return;
        }

        esperandoConfirmacion = false;
        if (panelDialogo != null) panelDialogo.SetActive(false);

        if (pasoCompletado.fasePractica == 3)
        {
            ActivarFever();
        }
        else if (pasoCompletado.fasePractica == 4)
        {
            combateBossActivo = true;
            ActivarFever();
        }

        indicePasoActual++;
        ReanudarMusica();
    }

    public void SpawnNote(int lane, float targetBeat, TipoNota tipo)
    {
        GameObject prefabAUsar = notePrefab;

        if (tipo == TipoNota.CambioCarril && prefabCambioCarril != null)
        {
            prefabAUsar = prefabCambioCarril;
        }
        else if (tipo == TipoNota.DobleGolpe && prefabDobleGolpe != null)
        {
            prefabAUsar = prefabDobleGolpe;
        }
        else if (tipo == TipoNota.ParryFever && prefabParryFever != null)
        {
            prefabAUsar = prefabParryFever;
        }

        GameObject note = Instantiate(prefabAUsar);
        NoteObjectTutorial noteScript = note.GetComponent<NoteObjectTutorial>();
        noteScript.Initialize(targetBeat, this, lane, tipo);
    }

    public void SumarPuntos(string calificacion, int puntosBase)
    {
        combo++;
        int multiplicadorFever = enFever ? 2 : 1;
        puntuacion += puntosBase * combo * multiplicadorFever;

        if (!enFever)
        {
            if (calificacion == "PERFECT") feverActual += cargaPerfect;
            else if (calificacion == "GREAT") feverActual += cargaGreat;

            if (feverActual >= feverMaximo) ActivarFever();
            else if (barraFever != null) barraFever.value = feverActual;
        }

        if (calificacion == "PARRY!" && combateBossActivo)
        {
            vidaActualBoss--;
            if (barraVidaBoss != null)
            {
                barraVidaBoss.value = vidaActualBoss;
            }

            if (vidaActualBoss <= 0)
            {
                if (barraVidaBoss != null)
                {
                    barraVidaBoss.gameObject.SetActive(false);
                }
                if (objetoBossTutorial != null)
                {
                    objetoBossTutorial.SetActive(false);
                }
                combateBossActivo = false;
                DesactivarFever();
                LimpiarNotasParryActivas();
            }
        }

        Color colorTexto = Color.green;
        if (calificacion == "PERFECT") colorTexto = Color.cyan;
        else if (calificacion == "PARRY!") colorTexto = Color.yellow;

        string textoMostrar = enFever ? calificacion + " x2" : calificacion;
        ActualizarUI(textoMostrar, colorTexto);
    }

    void ActivarFever()
    {
        enFever = true;
        feverActual = feverMaximo;
        tiempoRestanteFever = duracionFever;

        if (barraFever != null) barraFever.value = feverMaximo;
        if (textoFever != null)
        {
            textoFever.text = "FEVER";
            textoFever.color = Color.yellow;
        }
    }

    void DesactivarFever()
    {
        enFever = false;
        feverActual = 0f;
        tiempoRestanteFever = 0f;
        if (barraFever != null) barraFever.value = 0f;
        if (textoFever != null) textoFever.text = "";
    }

    void LimpiarNotasParryActivas()
    {
        NoteObjectTutorial[] notasActivas = FindObjectsByType<NoteObjectTutorial>(FindObjectsSortMode.None);
        for (int i = 0; i < notasActivas.Length; i++)
        {
            if (notasActivas[i].tipo == TipoNota.ParryFever && !notasActivas[i].fueGolpeada)
            {
                Destroy(notasActivas[i].gameObject);
            }
        }
    }

    public void RegistrarMiss()
    {
        combo = 0;
        ActualizarUI("MISS", Color.red);
    }

    void ActualizarUI(string calificacion, Color colorCalificacion)
    {
        if (textoPuntos != null) textoPuntos.text = "Puntos: " + puntuacion;
        if (textoCombo != null) textoCombo.text = combo > 0 ? "Combo: x" + combo : "";
        if (textoCalificacion != null)
        {
            textoCalificacion.text = calificacion;
            textoCalificacion.color = colorCalificacion;
            CancelInvoke("LimpiarCalificacion");
            Invoke("LimpiarCalificacion", 0.5f);
        }
    }

    void LimpiarCalificacion()
    {
        if (textoCalificacion != null) textoCalificacion.text = "";
    }

    public void PausarMusica()
    {
        isPaused = true;
        pauseBeginTime = AudioSettings.dspTime;
        musicSource.Pause();
    }

    public void ReanudarMusica()
    {
        isPaused = false;
        dspSongTime += (float)(AudioSettings.dspTime - pauseBeginTime);
        musicSource.UnPause();
    }

    void ConfigurarPasosPorDefecto()
    {
        pasos.Add(new PasoTutorial
        {
            beatActivacion = 1.0f,
            tituloPaso = "1. Controles y 3 Carriles",
            mensajePersonaje = "¡Bienvenido a Beat Busters! El tablero tiene 3 pistas verticales. Presiona FLECHA IZQUIERDA, FLECHA ARRIBA y FLECHA DERECHA justo cuando las unidades crucen la zona inferior. ¡Prueba estos compases!",
            fasePractica = 1,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 10.5f,
            tituloPaso = "2. Tipos de Unidades",
            mensajePersonaje = "Presta atención a las unidades especiales:\n• Escudo Azul (Doble Golpe): Presiona 2 veces seguidas la tecla del carril para romperlo.\n• Unidad Magenta (Cambio de Carril): Rebota al carril vecino para un segundo golpe. ¡Inténtalo!",
            fasePractica = 2,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 22.5f,
            tituloPaso = "3. Sistema Fever y Nota Parry",
            mensajePersonaje = "Al llenar la barra hasta 300 entras en MODO FEVER por 6 segundos (puntos x2) y aparecen Círculos Dorados de PARRY. ¡Golpéalo con la BARRA ESPACIADORA!",
            fasePractica = 3,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 44.5f,
            tituloPaso = "4. Lucha contra Bosses",
            mensajePersonaje = "¡Un Boss ha aparecido! Cada jefe tiene ataques especiales. En niveles normales el Parry te protege, pero contra los BOSSES sirve para CONTRAATACARLOS y bajarles vida. ¡Dale 3 Parries con SPACE para derrotarlo!",
            fasePractica = 4,
            esPasoFinal = false
        });

        pasos.Add(new PasoTutorial
        {
            beatActivacion = 999.0f,
            tituloPaso = "¡Tutorial Completado!",
            mensajePersonaje = "¡Excelente contraataque! Ya dominas los controles, las unidades especiales, el Modo Fever y cómo derrotar a los jefes. ¡Estás listo para el Mundo 1!",
            fasePractica = 0,
            esPasoFinal = true
        });
    }
}