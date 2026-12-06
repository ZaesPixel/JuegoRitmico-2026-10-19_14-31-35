using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Globalization;
using TMPro;

public enum TipoBoss
{
    Ninguno,
    KillerQueen,
    Algorism,
    SuperShooter,
    Marlena,
    Undefeatable
}

public class Conductor : MonoBehaviour
{
    public float bpm = 120f;
    public float secPerBeat;
    public float songPosition;
    public float songPositionInBeats;
    public double dspSongTime;
    public AudioSource musicSource;
    public float beatsAdvance = 4f;
    public float offset = 0f;
    public float musicStartDelay = 3f;

    private int ultimoFrameMiss = -1;
    private float ultimoTiempoMiss = -999f;

    public bool isPaused = false;
    private double pauseBeginTime;
    private double ultimoDspTime;
    private bool cancionIniciada = false;
    private bool juegoTerminado = false;

    public TextAsset mapaFacil;
    public TextAsset mapaDificil;
    public bool jugarEnDificil = false;

    [Header("Densidad de Notas - Modo Normal / Fácil")]
    public int cadaCuantasNotasNormal = 2;
    public float separacionMinimaBeatsNormal = 1.5f;

    [Header("Densidad de Notas - Modo Difícil")]
    public int cadaCuantasNotasDificil = 1;
    public float separacionMinimaBeatsDificil = 0.5f;

    public GameObject notePrefab;
    public GameObject prefabCambioCarril;
    public GameObject prefabDobleGolpe;
    public GameObject prefabParryFever;
    public GameObject prefabNotaCongelada;
    public GameObject prefabNotaFalsaDron;

    public Transform[] spawnPoints;
    public Transform[] hitZones;
    public GameObject[] receptores;
    public List<Note> mapNotes = new List<Note>();
    public int currentNoteIndex = 0;

    [Header("Personaje, Dificultad y Casilla de Vida Personalizada")]
    public Image imagenPersonajeJuego;
    public Sprite spriteJuegoBeatBoy;
    public Sprite spriteJuegoQuaverQueen;

    public Image imagenContenedorVidas;
    public Sprite marcoVidaBeatBoy;
    public Sprite marcoVidaQuaverQueen;
    public Sprite spriteCuadritoBeatBoy;
    public Sprite spriteCuadritoQuaverQueen;

    public int vidasBeatBoy = 10;
    public int vidasQuaverQueen = 6;
    public float beatsAdvanceBeatBoy = 4f;
    public float beatsAdvanceQuaverQueen = 3f;
    private float multiplicadorPersonaje = 1f;

    private int vidasMaximasActivas = 10;
    private int vidasActuales = 10;
    public GameObject prefabCuadritoVida;
    public Transform contenedorVidas;
    private List<GameObject> listaCuadritosVida = new List<GameObject>();

    [Header("Selección de Boss por Nivel")]
    public bool esNivelConBoss = false;
    public TipoBoss tipoBoss = TipoBoss.Ninguno;
    public string nombreBoss = "Boss";
    public GameObject objetoBossDerecha;
    public Image imagenBossDerecha;
    public Sprite spriteBossActual;
    public int lpBossMaximos = 100;
    public int lpBossActuales = 100;
    public int danoPorParryBoss = 20;
    public TMP_Text textoLPBoss;
    public Slider barraLPBoss;

    [Header("Killer Queen - Cambio de Tempo")]
    public float beatFaseDrumAndBass = 64f;
    public float pitchDrumAndBass = 1.15f;
    public float beatFaseBreakcore = 128f;
    public float pitchBreakcore = 1.32f;
    private int faseKillerQueen = 0;

    [Header("Algorism - Glitch y Controles Invertidos")]
    public GameObject panelGlitchVisual;
    public float intervaloGlitch = 12f;
    public float duracionGlitch = 4f;
    public bool glitchActivo = false;
    private float timerGlitch = 0f;
    private Vector3 posOriginalPuntos;
    private Vector3 posOriginalCombo;

    [Header("Super Shooter - Anuncios Pop-Up")]
    public GameObject[] anunciosPopUp;
    public float intervaloAnuncio = 10f;
    public float duracionMinAnuncio = 1f;
    public float duracionMaxAnuncio = 3f;
    private float timerAnuncio = 0f;

    [Header("Marlena - Notas Congeladas")]
    public int frecuenciaNotaCongelada = 6;
    public float progresoCongelacionMarlena = 0.55f;
    public float duracionCongelacionMarlena = 0.45f;

    [Header("Undefeatable - Drones Falsos y Escudo")]
    public int frecuenciaDronFalso = 4;
    public int escudosDronMaximos = 9;
    public int escudosDronRestantes = 9;
    public TMP_Text textoEscudosBoss;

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

    public int frecuenciaDobleGolpe = 5;
    public int frecuenciaCambioCarril = 8;
    public int frecuenciaParryEnFever = 3;

    public GameObject panelResultados;
    public TMP_Text textoTituloResultados;
    public TMP_Text textoPuntajeFinal;
    public TMP_Text textoRangoFinal;
    public string escenaPanelMundos = "MenuPrincipal";

    public int puntosParaD = 2000;
    public int puntosParaC = 5000;
    public int puntosParaB = 10000;
    public int puntosParaA = 18000;
    public int puntosParaS = 28000;
    public int puntosParaSS = 40000;

    [System.Serializable]
    public struct Note
    {
        public float targetBeat;
        public int laneIndex;
        public TipoNota tipo;
    }

    void Start()
    {
        Time.timeScale = 1f;

        if (bpm <= 0f) bpm = 120f;
        if (lpBossMaximos <= 0) lpBossMaximos = 100;
        if (danoPorParryBoss <= 0) danoPorParryBoss = 20;
        if (escudosDronMaximos <= 0) escudosDronMaximos = 9;

        AplicarConfiguracionPersonaje();
        NormalizarConfiguracionBoss();

        if (beatsAdvance <= 0f) beatsAdvance = 4f;

        lpBossActuales = lpBossMaximos;
        escudosDronRestantes = escudosDronMaximos;
        juegoTerminado = false;
        cancionIniciada = false;
        glitchActivo = false;
        faseKillerQueen = 0;
        timerGlitch = 0f;
        timerAnuncio = 0f;

        if (frecuenciaDobleGolpe <= 0) frecuenciaDobleGolpe = 5;
        if (frecuenciaCambioCarril <= 0) frecuenciaCambioCarril = 8;
        if (frecuenciaParryEnFever <= 0) frecuenciaParryEnFever = 3;

        secPerBeat = 60f / bpm;
        CargarMapaOsu();

        ultimoDspTime = AudioSettings.dspTime;
        dspSongTime = ultimoDspTime + musicStartDelay;
        songPosition = -musicStartDelay - offset;
        songPositionInBeats = songPosition / secPerBeat;

        if (musicSource != null)
        {
            musicSource.pitch = 1f;
            musicSource.PlayScheduled(dspSongTime);
        }

        if (barraFever != null)
        {
            barraFever.interactable = false;
            barraFever.maxValue = feverMaximo;
            barraFever.value = 0f;
        }

        GenerarCuadritosVida();

        if (textoPuntos != null) posOriginalPuntos = textoPuntos.rectTransform.anchoredPosition;
        if (textoCombo != null) posOriginalCombo = textoCombo.rectTransform.anchoredPosition;

        ConfigurarBossInicial();

        if (textoFever != null) textoFever.text = "";
        if (panelResultados != null) panelResultados.SetActive(false);

        ActualizarUI("", Color.white);
    }

    void NormalizarConfiguracionBoss()
    {
        if (!esNivelConBoss)
        {
            tipoBoss = TipoBoss.Ninguno;
        }
        else if (tipoBoss == TipoBoss.Ninguno)
        {
            esNivelConBoss = false;
        }
    }

    bool BossActivo(TipoBoss bossConsultado)
    {
        return esNivelConBoss && tipoBoss == bossConsultado;
    }

    void AplicarConfiguracionPersonaje()
    {
        int personaje = PlayerPrefs.GetInt("PersonajeSeleccionado", 0);

        if (vidasBeatBoy <= 0) vidasBeatBoy = 10;
        if (vidasQuaverQueen <= 0) vidasQuaverQueen = 6;
        if (beatsAdvanceBeatBoy <= 0f) beatsAdvanceBeatBoy = 4f;
        if (beatsAdvanceQuaverQueen <= 0f) beatsAdvanceQuaverQueen = 3f;

        if (personaje == 1)
        {
            jugarEnDificil = true;
            vidasMaximasActivas = vidasQuaverQueen;
            vidasActuales = vidasMaximasActivas;
            beatsAdvance = beatsAdvanceQuaverQueen;
            frecuenciaDobleGolpe = 3;
            frecuenciaCambioCarril = 5;
            cargaPerfect = 8f;
            cargaGreat = 4f;
            multiplicadorPersonaje = 1.5f;

            if (imagenPersonajeJuego != null && spriteJuegoQuaverQueen != null)
            {
                imagenPersonajeJuego.sprite = spriteJuegoQuaverQueen;
            }
            if (imagenContenedorVidas != null && marcoVidaQuaverQueen != null)
            {
                imagenContenedorVidas.sprite = marcoVidaQuaverQueen;
            }
        }
        else
        {
            jugarEnDificil = false;
            vidasMaximasActivas = vidasBeatBoy;
            vidasActuales = vidasMaximasActivas;
            beatsAdvance = beatsAdvanceBeatBoy;
            frecuenciaDobleGolpe = 5;
            frecuenciaCambioCarril = 8;
            cargaPerfect = 10f;
            cargaGreat = 5f;
            multiplicadorPersonaje = 1f;

            if (imagenPersonajeJuego != null && spriteJuegoBeatBoy != null)
            {
                imagenPersonajeJuego.sprite = spriteJuegoBeatBoy;
            }
            if (imagenContenedorVidas != null && marcoVidaBeatBoy != null)
            {
                imagenContenedorVidas.sprite = marcoVidaBeatBoy;
            }
        }
    }

    void GenerarCuadritosVida()
    {
        for (int i = 0; i < listaCuadritosVida.Count; i++)
        {
            if (listaCuadritosVida[i] != null) Destroy(listaCuadritosVida[i]);
        }
        listaCuadritosVida.Clear();

        if (prefabCuadritoVida == null || contenedorVidas == null) return;

        int personaje = PlayerPrefs.GetInt("PersonajeSeleccionado", 0);
        Sprite spriteCuadritoAUsar = (personaje == 1) ? spriteCuadritoQuaverQueen : spriteCuadritoBeatBoy;

        for (int i = 0; i < vidasMaximasActivas; i++)
        {
            GameObject nuevoCuadrito = Instantiate(prefabCuadritoVida, contenedorVidas);
            if (spriteCuadritoAUsar != null)
            {
                Image imgCuadrito = nuevoCuadrito.GetComponent<Image>();
                if (imgCuadrito != null) imgCuadrito.sprite = spriteCuadritoAUsar;
            }
            listaCuadritosVida.Add(nuevoCuadrito);
        }
    }

    void ActualizarCuadritosVida()
    {
        for (int i = 0; i < listaCuadritosVida.Count; i++)
        {
            if (listaCuadritosVida[i] != null)
            {
                listaCuadritosVida[i].SetActive(i < vidasActuales);
            }
        }
    }

    void ConfigurarBossInicial()
    {
        bool hayBoss = esNivelConBoss && tipoBoss != TipoBoss.Ninguno;

        if (objetoBossDerecha != null) objetoBossDerecha.SetActive(hayBoss);

        if (hayBoss && imagenBossDerecha != null && spriteBossActual != null)
        {
            imagenBossDerecha.sprite = spriteBossActual;
        }

        if (barraLPBoss != null)
        {
            barraLPBoss.interactable = false;
            barraLPBoss.gameObject.SetActive(hayBoss);
            barraLPBoss.maxValue = lpBossMaximos;
            barraLPBoss.value = lpBossActuales;
        }

        if (textoLPBoss != null) textoLPBoss.gameObject.SetActive(hayBoss);
        if (panelGlitchVisual != null) panelGlitchVisual.SetActive(false);

        if (anunciosPopUp != null)
        {
            for (int i = 0; i < anunciosPopUp.Length; i++)
            {
                if (anunciosPopUp[i] != null) anunciosPopUp[i].SetActive(false);
            }
        }

        if (textoEscudosBoss != null)
        {
            textoEscudosBoss.gameObject.SetActive(BossActivo(TipoBoss.Undefeatable));
        }
    }

    void CargarMapaOsu()
    {
        mapNotes.Clear();
        currentNoteIndex = 0;
        TextAsset archivoAUsar = jugarEnDificil ? mapaDificil : mapaFacil;
        if (archivoAUsar == null) archivoAUsar = mapaFacil != null ? mapaFacil : mapaDificil;
        if (archivoAUsar == null) return;

        int pasoNotas = jugarEnDificil ? cadaCuantasNotasDificil : cadaCuantasNotasNormal;
        float separacionMinima = jugarEnDificil ? separacionMinimaBeatsDificil : separacionMinimaBeatsNormal;

        if (pasoNotas < 1) pasoNotas = 1;
        if (separacionMinima < 0f) separacionMinima = 0f;

        bool marlenaActiva = BossActivo(TipoBoss.Marlena);
        bool undefeatableActivo = BossActivo(TipoBoss.Undefeatable);

        string[] lineas = archivoAUsar.text.Split('\n');
        bool leyendoNotas = false;
        int indiceLineaNota = 0;
        int notasAgregadas = 0;
        float ultimoBeatAgregado = -999f;

        foreach (string linea in lineas)
        {
            string limpia = linea.Trim();
            if (limpia == "[HitObjects]")
            {
                leyendoNotas = true;
                continue;
            }

            if (leyendoNotas && limpia.StartsWith("["))
            {
                break;
            }

            if (leyendoNotas && !string.IsNullOrWhiteSpace(limpia))
            {
                string[] datos = limpia.Split(',');
                if (datos.Length >= 3)
                {
                    float x;
                    float tiempoMs;
                    if (!float.TryParse(datos[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x)) continue;
                    if (!float.TryParse(datos[2], NumberStyles.Float, CultureInfo.InvariantCulture, out tiempoMs)) continue;

                    indiceLineaNota++;
                    if (indiceLineaNota % pasoNotas != 0)
                    {
                        continue;
                    }

                    float tiempoEnSegundos = tiempoMs / 1000f;
                    float beatExacto = tiempoEnSegundos / secPerBeat;

                    if (beatExacto - ultimoBeatAgregado < separacionMinima)
                    {
                        continue;
                    }

                    notasAgregadas++;
                    ultimoBeatAgregado = beatExacto;

                    int carril = 0;
                    if (x > 170f) carril = 1;
                    if (x > 341f) carril = 2;

                    TipoNota tipoAsignado = TipoNota.Normal;

                    if (marlenaActiva && frecuenciaNotaCongelada > 0 && notasAgregadas % frecuenciaNotaCongelada == 0)
                    {
                        tipoAsignado = TipoNota.NotaCongelada;
                    }
                    else if (frecuenciaCambioCarril > 0 && notasAgregadas % frecuenciaCambioCarril == 0)
                    {
                        tipoAsignado = TipoNota.CambioCarril;
                    }
                    else if (frecuenciaDobleGolpe > 0 && notasAgregadas % frecuenciaDobleGolpe == 0)
                    {
                        tipoAsignado = TipoNota.DobleGolpe;
                    }

                    mapNotes.Add(new Note { targetBeat = beatExacto, laneIndex = carril, tipo = tipoAsignado });

                    if (undefeatableActivo && frecuenciaDronFalso > 0 && notasAgregadas % frecuenciaDronFalso == 0)
                    {
                        int carrilDron = (carril + Random.Range(1, 3)) % 3;
                        mapNotes.Add(new Note { targetBeat = beatExacto, laneIndex = carrilDron, tipo = TipoNota.NotaFalsaDron });
                    }
                }
            }
        }
    }

    void Update()
    {
        if (juegoTerminado) return;

        double dspActual = AudioSettings.dspTime;
        double deltaDsp = dspActual - ultimoDspTime;
        ultimoDspTime = dspActual;

        if (!isPaused)
        {
            float pitchActual = (musicSource != null && musicSource.isPlaying) ? musicSource.pitch : 1f;
            songPosition += (float)(deltaDsp * pitchActual);
            songPositionInBeats = songPosition / secPerBeat;

            if (musicSource != null && musicSource.isPlaying && songPosition > 0.2f)
            {
                cancionIniciada = true;
            }

            if (cancionIniciada && songPosition > 0.5f && musicSource != null && !musicSource.isPlaying && currentNoteIndex >= mapNotes.Count)
            {
                bool gano = !esNivelConBoss || lpBossActuales <= 0;
                FinalizarPartida(gano);
                return;
            }

            if (esNivelConBoss && tipoBoss != TipoBoss.Ninguno)
            {
                ActualizarHabilidadBoss();
            }

            if (currentNoteIndex < mapNotes.Count)
            {
                while (currentNoteIndex < mapNotes.Count && mapNotes[currentNoteIndex].targetBeat < songPositionInBeats + beatsAdvance)
                {
                    TipoNota tipoFinal = mapNotes[currentNoteIndex].tipo;

                    if (enFever && tipoFinal != TipoNota.NotaFalsaDron && frecuenciaParryEnFever > 0 && currentNoteIndex % frecuenciaParryEnFever == 0)
                    {
                        tipoFinal = TipoNota.ParryFever;
                    }

                    SpawnNote(mapNotes[currentNoteIndex].laneIndex, mapNotes[currentNoteIndex].targetBeat, tipoFinal);
                    currentNoteIndex++;
                }
            }
        }

        if (enFever)
        {
            tiempoRestanteFever -= Time.deltaTime;
            feverActual = Mathf.Max(0f, (tiempoRestanteFever / duracionFever) * feverMaximo);

            if (barraFever != null)
            {
                barraFever.value = feverActual;
            }

            if (tiempoRestanteFever <= 0f)
            {
                enFever = false;
                feverActual = 0f;

                if (barraFever != null)
                {
                    barraFever.value = 0f;
                }

                if (textoFever != null)
                {
                    textoFever.text = "";
                }
            }
        }
    }

    void ActualizarHabilidadBoss()
    {
        if (BossActivo(TipoBoss.KillerQueen))
        {
            if (faseKillerQueen == 0 && songPositionInBeats >= beatFaseDrumAndBass)
            {
                faseKillerQueen = 1;
                if (musicSource != null) musicSource.pitch = pitchDrumAndBass;
                ActualizarUI("DRUM N BASS!", Color.magenta);
            }
            else if (faseKillerQueen == 1 && songPositionInBeats >= beatFaseBreakcore)
            {
                faseKillerQueen = 2;
                if (musicSource != null) musicSource.pitch = pitchBreakcore;
                ActualizarUI("BREAKCORE!!", Color.red);
            }
        }

        if (BossActivo(TipoBoss.Algorism))
        {
            timerGlitch += Time.deltaTime;
            if (!glitchActivo && timerGlitch >= intervaloGlitch)
            {
                timerGlitch = 0f;
                ActivarGlitchAlgorism(true);
            }
            else if (glitchActivo)
            {
                if (textoPuntos != null)
                    textoPuntos.rectTransform.anchoredPosition = posOriginalPuntos + new Vector3(Random.Range(-8f, 8f), Random.Range(-8f, 8f), 0f);
                if (textoCombo != null)
                    textoCombo.rectTransform.anchoredPosition = posOriginalCombo + new Vector3(Random.Range(-8f, 8f), Random.Range(-8f, 8f), 0f);

                if (timerGlitch >= duracionGlitch)
                {
                    timerGlitch = 0f;
                    ActivarGlitchAlgorism(false);
                }
            }
        }

        if (BossActivo(TipoBoss.SuperShooter))
        {
            timerAnuncio += Time.deltaTime;
            if (timerAnuncio >= intervaloAnuncio)
            {
                timerAnuncio = 0f;
                MostrarAnuncioPopUp();
            }
        }
    }

    void ActivarGlitchAlgorism(bool activar)
    {
        glitchActivo = activar;
        if (panelGlitchVisual != null) panelGlitchVisual.SetActive(activar);

        if (activar)
        {
            ActualizarUI("SYSTEM GLITCH!", Color.green);
        }
        else
        {
            if (textoPuntos != null) textoPuntos.rectTransform.anchoredPosition = posOriginalPuntos;
            if (textoCombo != null) textoCombo.rectTransform.anchoredPosition = posOriginalCombo;
        }
    }

    void MostrarAnuncioPopUp()
    {
        if (!BossActivo(TipoBoss.SuperShooter) || anunciosPopUp == null || anunciosPopUp.Length == 0) return;
        int indice = Random.Range(0, anunciosPopUp.Length);
        if (anunciosPopUp[indice] != null)
        {
            anunciosPopUp[indice].SetActive(true);
            CancelInvoke("OcultarAnunciosPopUp");
            Invoke("OcultarAnunciosPopUp", Random.Range(duracionMinAnuncio, duracionMaxAnuncio));
        }
    }

    void OcultarAnunciosPopUp()
    {
        if (anunciosPopUp == null) return;
        for (int i = 0; i < anunciosPopUp.Length; i++)
        {
            if (anunciosPopUp[i] != null) anunciosPopUp[i].SetActive(false);
        }
    }

    public int ObtenerCarrilConGlitch(int carrilOriginal)
    {
        if (!BossActivo(TipoBoss.Algorism) || !glitchActivo)
        {
            return carrilOriginal;
        }

        if (carrilOriginal == 0) return 2;
        if (carrilOriginal == 2) return 0;
        return 1;
    }

    public void ExplotarDronUndefeatable()
    {
        if (juegoTerminado || !BossActivo(TipoBoss.Undefeatable)) return;
        combo = 0;
        vidasActuales = Mathf.Max(0, vidasActuales - 1);
        ActualizarUI("DRON!", Color.red);

        if (vidasActuales <= 0)
        {
            FinalizarPartida(false);
        }
    }

    void SpawnNote(int lane, float targetBeat, TipoNota tipo)
    {
        if (notePrefab == null || spawnPoints == null || hitZones == null) return;
        if (lane < 0 || lane >= spawnPoints.Length || lane >= hitZones.Length) return;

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
        else if (tipo == TipoNota.NotaCongelada && prefabNotaCongelada != null)
        {
            prefabAUsar = prefabNotaCongelada;
        }
        else if (tipo == TipoNota.NotaFalsaDron && prefabNotaFalsaDron != null)
        {
            prefabAUsar = prefabNotaFalsaDron;
        }

        GameObject note = Instantiate(prefabAUsar);
        NoteObject noteScript = note.GetComponent<NoteObject>();
        if (noteScript != null)
        {
            noteScript.Initialize(targetBeat, this, lane, tipo);
        }
    }

    public void SumarPuntos(string calificacion, int puntosBase)
    {
        if (juegoTerminado) return;

        combo++;
        int multiplicadorFever = enFever ? 2 : 1;
        puntuacion += Mathf.RoundToInt(puntosBase * combo * multiplicadorFever * multiplicadorPersonaje);

        if (!enFever)
        {
            if (calificacion == "PERFECT")
            {
                feverActual += cargaPerfect;
            }
            else if (calificacion == "GREAT")
            {
                feverActual += cargaGreat;
            }

            if (feverActual >= feverMaximo)
            {
                ActivarFever();
            }
            else if (barraFever != null)
            {
                barraFever.value = feverActual;
            }
        }

        if (esNivelConBoss && calificacion == "PARRY!")
        {
            DanarBoss(danoPorParryBoss);
        }

        Color colorTexto = Color.green;
        if (calificacion == "PERFECT") colorTexto = Color.cyan;
        else if (calificacion == "PARRY!") colorTexto = Color.yellow;

        string textoMostrar = enFever ? calificacion + " x2" : calificacion;
        ActualizarUI(textoMostrar, colorTexto);
    }

    void DanarBoss(int cantidadDano)
    {
        if (BossActivo(TipoBoss.Undefeatable) && escudosDronRestantes > 0)
        {
            escudosDronRestantes--;
            int carrilDron = Random.Range(0, 3);
            SpawnNote(carrilDron, songPositionInBeats + 2f, TipoNota.NotaFalsaDron);
            ActualizarUIBoss();
            ActualizarUI("ESCUDO DRON (" + escudosDronRestantes + ")", new Color(1f, 0.5f, 0f));
            return;
        }

        lpBossActuales = Mathf.Max(0, lpBossActuales - cantidadDano);
        ActualizarUIBoss();

        if (lpBossActuales <= 0)
        {
            if (objetoBossDerecha != null) objetoBossDerecha.SetActive(false);
            if (barraLPBoss != null) barraLPBoss.gameObject.SetActive(false);
            if (textoLPBoss != null) textoLPBoss.gameObject.SetActive(false);
            if (textoEscudosBoss != null) textoEscudosBoss.gameObject.SetActive(false);
            FinalizarPartida(true);
        }
    }

    void ActivarFever()
    {
        enFever = true;
        feverActual = feverMaximo;
        tiempoRestanteFever = duracionFever;

        if (barraFever != null)
        {
            barraFever.value = feverMaximo;
        }

        if (textoFever != null)
        {
            textoFever.text = "FEVER";
            textoFever.color = Color.yellow;
        }
    }

    public void RegistrarMiss()
    {
        if (juegoTerminado) return;

        if (Time.frameCount == ultimoFrameMiss || Time.unscaledTime - ultimoTiempoMiss < 0.08f)
        {
            return;
        }

        ultimoFrameMiss = Time.frameCount;
        ultimoTiempoMiss = Time.unscaledTime;

        combo = 0;
        vidasActuales = Mathf.Max(0, vidasActuales - 1);
        ActualizarUI("MISS", Color.red);

        if (vidasActuales <= 0)
        {
            FinalizarPartida(false);
        }
    }

    void FinalizarPartida(bool ganoNivel)
    {
        if (juegoTerminado) return;

        juegoTerminado = true;
        isPaused = true;

        ActivarGlitchAlgorism(false);
        OcultarAnunciosPopUp();

        if (musicSource != null)
        {
            musicSource.pitch = 1f;
            musicSource.Stop();
        }

        if (contenedorVidas != null)
        {
            contenedorVidas.gameObject.SetActive(false);
        }

        if (imagenPersonajeJuego != null)
        {
            imagenPersonajeJuego.gameObject.SetActive(false);
        }

        if (objetoBossDerecha != null)
        {
            objetoBossDerecha.SetActive(false);
        }

        if (receptores != null)
        {
            for (int i = 0; i < receptores.Length; i++)
            {
                if (receptores[i] != null)
                {
                    receptores[i].SetActive(false);
                }
            }
        }

        NoteObject[] notasEnEscena = FindObjectsByType<NoteObject>(FindObjectsSortMode.None);
        for (int i = 0; i < notasEnEscena.Length; i++)
        {
            Destroy(notasEnEscena[i].gameObject);
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (panelResultados != null)
        {
            panelResultados.SetActive(true);
        }

        if (textoTituloResultados != null)
        {
            textoTituloResultados.text = ganoNivel ? "¡NIVEL COMPLETADO!" : "GAME OVER";
            textoTituloResultados.color = ganoNivel ? Color.cyan : Color.red;
        }

        if (textoPuntajeFinal != null)
        {
            textoPuntajeFinal.text = "Puntaje Total: " + puntuacion;
        }

        if (textoRangoFinal != null)
        {
            string rango = CalcularRango(ganoNivel);
            textoRangoFinal.text = rango;
            textoRangoFinal.color = ObtenerColorRango(rango);
        }
    }

    string CalcularRango(bool ganoNivel)
    {
        if (!ganoNivel) return "F";
        if (puntuacion >= puntosParaSS) return "SS";
        if (puntuacion >= puntosParaS) return "S";
        if (puntuacion >= puntosParaA) return "A";
        if (puntuacion >= puntosParaB) return "B";
        if (puntuacion >= puntosParaC) return "C";
        if (puntuacion >= puntosParaD) return "D";
        return "F";
    }

    Color ObtenerColorRango(string rango)
    {
        switch (rango)
        {
            case "SS": return new Color(1f, 0.85f, 0.1f);
            case "S": return Color.yellow;
            case "A": return Color.green;
            case "B": return Color.cyan;
            case "C": return new Color(0.4f, 0.7f, 1f);
            case "D": return new Color(1f, 0.5f, 0.2f);
            default: return Color.red;
        }
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAPanelMundos()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaPanelMundos);
    }

    void ActualizarUIBoss()
    {
        if (!esNivelConBoss || tipoBoss == TipoBoss.Ninguno) return;
        if (textoLPBoss != null) textoLPBoss.text = nombreBoss + " LP: " + lpBossActuales + "/" + lpBossMaximos;
        if (barraLPBoss != null) barraLPBoss.value = lpBossActuales;
        if (textoEscudosBoss != null && BossActivo(TipoBoss.Undefeatable))
        {
            textoEscudosBoss.text = "Escudos Dron: " + escudosDronRestantes + "/" + escudosDronMaximos;
        }
    }

    void ActualizarUI(string calificacion, Color colorCalificacion)
    {
        if (textoPuntos != null) textoPuntos.text = "Puntos: " + puntuacion;
        if (textoCombo != null) textoCombo.text = combo > 0 ? "Combo: x" + combo : "";
        ActualizarCuadritosVida();
        ActualizarUIBoss();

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
        if (juegoTerminado) return;
        isPaused = true;
        pauseBeginTime = AudioSettings.dspTime;
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
        if (musicSource != null)
        {
            musicSource.Pause();
        }
    }

    public void ReanudarMusica()
    {
        if (juegoTerminado) return;
        isPaused = false;
        dspSongTime += (float)(AudioSettings.dspTime - pauseBeginTime);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
        if (musicSource != null)
        {
            musicSource.UnPause();
        }
    }
}
