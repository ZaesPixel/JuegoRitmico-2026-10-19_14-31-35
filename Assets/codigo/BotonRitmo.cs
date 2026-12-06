using UnityEngine;

public class BotonRitmo : MonoBehaviour
{
    public KeyCode teclaAsignada;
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

            objetivo.golpesRestantes--;

            if (objetivo.golpesRestantes > 0)
            {
                if (objetivo.tipo == TipoNota.CambioCarril)
                {
                    int nuevoCarril = (objetivo.carrilActual + 1) % cond.hitZones.Length;
                    objetivo.ActivarRebote(nuevoCarril, 2f, 0.35f);
                    cond.SumarPuntos(calificacion, puntos);
                    puedePresionar = false;
                    notaActual = null;
                }
                else if (objetivo.tipo == TipoNota.DobleGolpe)
                {
                    objetivo.RecibirPrimerGolpe();
                    cond.SumarPuntos(calificacion, puntos);
                }
            }
            else
            {
                objetivo.fueGolpeada = true;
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
        if (notaEntrante != null && !notaEntrante.fueGolpeada)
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
