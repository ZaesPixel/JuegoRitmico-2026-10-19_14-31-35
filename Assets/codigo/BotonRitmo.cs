using UnityEngine;

public class BotonRitmo : MonoBehaviour
{
    public KeyCode teclaAsignada;
    public GameObject prefabRupturaNormal;
    public GameObject prefabRupturaCambioCarril;
    public GameObject prefabRupturaDobleGolpe;
    public GameObject prefabRupturaDobleGolpeSegundo;
    public GameObject prefabRupturaParryFever;

    private SpriteRenderer sr;
    public Color colorPresionado = new Color(0.5f, 0.5f, 0.5f, 1f);
    private Color colorOriginal;

    public float ventanaPerfect = 0.10f;
    public float ventanaGreat = 0.28f;

    private bool puedePresionar = false;
    private NoteObject notaActual;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            colorOriginal = sr.color;
        }
    }

    void Update()
    {
        if (notaActual != null && notaActual.conductor == null)
        {
            notaActual = null;
            puedePresionar = false;
        }

        if (Input.GetKeyDown(teclaAsignada))
        {
            if (sr != null) sr.color = colorPresionado;

            if (puedePresionar && notaActual != null && notaActual.tipo != TipoNota.ParryFever)
            {
                if (notaActual.conductor != null && !notaActual.conductor.isPaused)
                {
                    EvaluarTiempo(false);
                }
            }
        }

        if (Input.GetKeyUp(teclaAsignada))
        {
            if (sr != null) sr.color = colorOriginal;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (puedePresionar && notaActual != null && notaActual.tipo == TipoNota.ParryFever)
            {
                if (notaActual.conductor != null && !notaActual.conductor.isPaused)
                {
                    EvaluarTiempo(true);
                }
            }
        }
    }

    private GameObject ObtenerPrefabRuptura(TipoNota tipo, bool esSegundoGolpeDoble)
    {
        switch (tipo)
        {
            case TipoNota.CambioCarril:
                return prefabRupturaCambioCarril != null ? prefabRupturaCambioCarril : prefabRupturaNormal;
            case TipoNota.DobleGolpe:
                if (esSegundoGolpeDoble)
                {
                    return prefabRupturaDobleGolpeSegundo != null ? prefabRupturaDobleGolpeSegundo : prefabRupturaDobleGolpe;
                }
                return prefabRupturaDobleGolpe != null ? prefabRupturaDobleGolpe : prefabRupturaNormal;
            case TipoNota.ParryFever:
                return prefabRupturaParryFever != null ? prefabRupturaParryFever : prefabRupturaNormal;
            default:
                return prefabRupturaNormal;
        }
    }

    private void InstanciarRuptura(TipoNota tipo, Vector3 posicion, Vector3 escalaNota, bool esSegundoGolpeDoble = false)
    {
        GameObject prefabElegido = ObtenerPrefabRuptura(tipo, esSegundoGolpeDoble);
        if (prefabElegido != null)
        {
            GameObject efecto = Instantiate(prefabElegido, posicion, Quaternion.identity);
            efecto.transform.localScale = escalaNota;
        }
    }

    void EvaluarTiempo(bool esParry)
    {
        if (notaActual == null || notaActual.conductor == null) return;

        Conductor cond = notaActual.conductor;
        NoteObject objetivo = notaActual;

        if (objetivo.tipo == TipoNota.NotaFalsaDron)
        {
            objetivo.fueGolpeada = true;
            puedePresionar = false;
            notaActual = null;
            cond.ExplotarDronUndefeatable();
            Destroy(objetivo.gameObject);
            return;
        }

        float tiempoExactoNota = objetivo.beatOfThisNote * cond.secPerBeat;
        float diferenciaTiempo = Mathf.Abs(cond.songPosition - tiempoExactoNota);

        if (diferenciaTiempo <= ventanaGreat)
        {
            string calificacion = diferenciaTiempo <= ventanaPerfect ? "PERFECT" : "GREAT";
            int puntos = diferenciaTiempo <= ventanaPerfect ? 100 : 50;

            if (esParry)
            {
                calificacion = "PARRY!";
                puntos = 250;
            }

            Vector3 posicionGolpe = objetivo.transform.position;
            Vector3 escalaActualNota = objetivo.transform.localScale;
            TipoNota tipoParaRuptura = objetivo.tipoOriginal;
            objetivo.golpesRestantes--;

            if (objetivo.golpesRestantes > 0)
            {
                if (objetivo.tipo == TipoNota.CambioCarril && cond.hitZones != null && cond.hitZones.Length > 0)
                {
                    int nuevoCarril = (objetivo.carrilActual + 1) % cond.hitZones.Length;
                    objetivo.ActivarRebote(nuevoCarril, 2f, 0.35f);
                    cond.SumarPuntos(calificacion, puntos);
                    puedePresionar = false;
                    notaActual = null;
                }
                else if (objetivo.tipo == TipoNota.DobleGolpe)
                {
                    Vector3 posRobotArriba = objetivo.PosicionRobotSuperior;
                    objetivo.RecibirPrimerGolpe();
                    InstanciarRuptura(tipoParaRuptura, posRobotArriba, escalaActualNota, false);
                    cond.SumarPuntos(calificacion, puntos);
                }
            }
            else
            {
                objetivo.fueGolpeada = true;
                bool esSegundoDoble = (tipoParaRuptura == TipoNota.DobleGolpe);
                Vector3 posFinal = esSegundoDoble ? objetivo.PosicionRobotInferior : posicionGolpe;
                InstanciarRuptura(tipoParaRuptura, posFinal, escalaActualNota, esSegundoDoble);
                cond.SumarPuntos(calificacion, puntos);
                puedePresionar = false;
                notaActual = null;
                Destroy(objetivo.gameObject);
            }
        }
        else
        {
            objetivo.fueGolpeada = true;
            puedePresionar = false;
            notaActual = null;
            cond.RegistrarMiss();
            Destroy(objetivo.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        NoteObject notaEntrante = collision.GetComponent<NoteObject>();
        if (notaEntrante != null && !notaEntrante.fueGolpeada && notaEntrante.conductor != null)
        {
            puedePresionar = true;
            notaActual = notaEntrante;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        NoteObject notaSaliente = collision.GetComponent<NoteObject>();
        if (notaSaliente != null)
        {
            if (notaActual == notaSaliente)
            {
                puedePresionar = false;
                notaActual = null;
            }
        }
    }
}
