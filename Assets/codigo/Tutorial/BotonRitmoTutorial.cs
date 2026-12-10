using UnityEngine;

public class BotonRitmoTutorial : MonoBehaviour
{
    public KeyCode teclaAsignada;
    public GameObject prefabRupturaNormal;
    public GameObject prefabRupturaCambioCarril;
    public GameObject prefabRupturaDobleGolpe;
    public GameObject prefabRupturaParryFever;

    private SpriteRenderer sr;
    public Color colorPresionado = new Color(0.5f, 0.5f, 0.5f, 1f);
    private Color colorOriginal;

    public float ventanaPerfect = 0.10f;
    public float ventanaGreat = 0.28f;

    private bool puedePresionar = false;
    private NoteObjectTutorial notaActual;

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
        if (notaActual == null)
        {
            return;
        }

        if (notaActual.conductor == null)
        {
            notaActual = null;
            puedePresionar = false;
            return;
        }

        if (notaActual.conductor.isPaused)
        {
            return;
        }

        if (Input.GetKeyDown(teclaAsignada))
        {
            if (sr != null)
            {
                sr.color = colorPresionado;
            }

            if (puedePresionar && notaActual != null && notaActual.tipo != TipoNota.ParryFever)
            {
                EvaluarTiempo(false);
            }
        }

        if (Input.GetKeyUp(teclaAsignada))
        {
            if (sr != null)
            {
                sr.color = colorOriginal;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (puedePresionar && notaActual != null && notaActual.tipo == TipoNota.ParryFever)
            {
                EvaluarTiempo(true);
            }
        }
    }

    private GameObject ObtenerPrefabRuptura(TipoNota tipo)
    {
        switch (tipo)
        {
            case TipoNota.CambioCarril:
                return prefabRupturaCambioCarril != null ? prefabRupturaCambioCarril : prefabRupturaNormal;
            case TipoNota.DobleGolpe:
                return prefabRupturaDobleGolpe != null ? prefabRupturaDobleGolpe : prefabRupturaNormal;
            case TipoNota.ParryFever:
                return prefabRupturaParryFever != null ? prefabRupturaParryFever : prefabRupturaNormal;
            default:
                return prefabRupturaNormal;
        }
    }

    private void InstanciarRuptura(TipoNota tipo, Vector3 posicion)
    {
        GameObject prefabElegido = ObtenerPrefabRuptura(tipo);
        if (prefabElegido != null)
        {
            Instantiate(prefabElegido, posicion, Quaternion.identity);
        }
    }

    void EvaluarTiempo(bool esParry)
    {
        if (notaActual == null || notaActual.conductor == null)
        {
            return;
        }

        ConductorTutorial cond = notaActual.conductor;
        float tiempoExactoNota = notaActual.beatOfThisNote * cond.secPerBeat;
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

            Vector3 posicionGolpe = notaActual.transform.position;
            TipoNota tipoParaRuptura = notaActual.tipoOriginal;
            notaActual.golpesRestantes--;

            if (notaActual.golpesRestantes > 0)
            {
                if (notaActual.tipo == TipoNota.CambioCarril && cond.hitZones != null && cond.hitZones.Length > 0)
                {
                    int nuevoCarril = (notaActual.carrilActual + 1) % cond.hitZones.Length;
                    notaActual.ActivarRebote(nuevoCarril, 2f, 0.35f);
                    cond.SumarPuntos(calificacion, puntos);
                    puedePresionar = false;
                    notaActual = null;
                }
                else if (notaActual.tipo == TipoNota.DobleGolpe)
                {
                    Vector3 posRobotArriba = notaActual.PosicionRobotSuperior;
                    notaActual.RecibirPrimerGolpe();
                    InstanciarRuptura(tipoParaRuptura, posRobotArriba);
                    cond.SumarPuntos(calificacion, puntos);
                }
            }
            else
            {
                notaActual.fueGolpeada = true;
                Vector3 posFinal = (tipoParaRuptura == TipoNota.DobleGolpe)
                    ? notaActual.PosicionRobotInferior
                    : posicionGolpe;
                InstanciarRuptura(tipoParaRuptura, posFinal);
                cond.SumarPuntos(calificacion, puntos);
                Destroy(notaActual.gameObject);
                puedePresionar = false;
                notaActual = null;
            }
        }
        else
        {
            notaActual.fueGolpeada = true;
            cond.RegistrarMiss();
            Destroy(notaActual.gameObject);
            puedePresionar = false;
            notaActual = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        NoteObjectTutorial notaEntrante = collision.GetComponent<NoteObjectTutorial>();
        if (notaEntrante != null && notaEntrante.conductor != null)
        {
            puedePresionar = true;
            notaActual = notaEntrante;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        NoteObjectTutorial notaSaliente = collision.GetComponent<NoteObjectTutorial>();
        if (notaSaliente != null)
        {
            if (!notaSaliente.fueGolpeada &&
                notaSaliente.conductor != null &&
                notaSaliente.conductor.songPositionInBeats > notaSaliente.beatOfThisNote)
            {
                notaSaliente.conductor.RegistrarMiss();
            }

            if (notaActual == notaSaliente)
            {
                puedePresionar = false;
                notaActual = null;
            }
        }
    }
}