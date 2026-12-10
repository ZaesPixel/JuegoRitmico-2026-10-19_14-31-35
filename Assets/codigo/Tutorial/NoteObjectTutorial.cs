using UnityEngine;

public class NoteObjectTutorial : MonoBehaviour
{
    public float beatOfThisNote;
    public ConductorTutorial conductor;
    public Vector3 startPos;
    public Vector3 endPos;
    public bool fueGolpeada = false;

    public TipoNota tipo = TipoNota.Normal;
    public TipoNota tipoOriginal = TipoNota.Normal;
    public int carrilActual;
    public int golpesRestantes = 1;

    public Sprite spriteNormal;
    public Sprite spriteCambioCarril;
    public Sprite spriteDobleGolpe;
    public Sprite spriteParryFever;

    public float escalaInicial = 0.15f;
    public float offsetVerticalRobots = 0.35f;
    private Vector3 escalaOriginal;

    private bool enRebote = false;
    private float beatInicioRebote;
    private float duracionReboteBeats;
    private Vector3 posImpacto;
    private Vector3 posCumbre;
    private SpriteRenderer sr;

    public Vector3 PosicionRobotSuperior
    {
        get
        {
            return transform.position + Vector3.up * offsetVerticalRobots;
        }
    }

    public Vector3 PosicionRobotInferior
    {
        get
        {
            return transform.position;
        }
    }

    public void Initialize(float beat, ConductorTutorial cond, int lane, TipoNota tipoInicial)
    {
        beatOfThisNote = beat;
        conductor = cond;
        carrilActual = lane;
        tipo = tipoInicial;
        tipoOriginal = tipoInicial;

        escalaOriginal = transform.localScale;
        transform.localScale = escalaOriginal * escalaInicial;

        startPos = cond.spawnPoints[lane].position;
        endPos = cond.hitZones[lane].position;
        transform.position = startPos;

        golpesRestantes = (tipo == TipoNota.CambioCarril || tipo == TipoNota.DobleGolpe) ? 2 : 1;

        sr = GetComponent<SpriteRenderer>();
        ActualizarFigura();
    }

    public void RecibirPrimerGolpe()
    {
        tipo = TipoNota.Normal;
        ActualizarFigura();
    }

    public void ActivarRebote(int nuevoCarril, float beatsExtra, float alturaRetorno)
    {
        if (conductor == null)
        {
            return;
        }

        enRebote = true;
        fueGolpeada = false;
        beatInicioRebote = conductor.songPositionInBeats;
        duracionReboteBeats = beatsExtra;
        beatOfThisNote = beatInicioRebote + beatsExtra;

        posImpacto = transform.position;
        carrilActual = nuevoCarril;
        startPos = conductor.spawnPoints[nuevoCarril].position;
        endPos = conductor.hitZones[nuevoCarril].position;
        posCumbre = Vector3.Lerp(startPos, endPos, alturaRetorno);

        tipo = TipoNota.Normal;
        ActualizarFigura();
    }

    void ActualizarFigura()
    {
        if (sr == null) return;

        sr.color = Color.white;

        switch (tipo)
        {
            case TipoNota.Normal:
                if (spriteNormal != null) sr.sprite = spriteNormal;
                break;
            case TipoNota.CambioCarril:
                if (spriteCambioCarril != null) sr.sprite = spriteCambioCarril;
                break;
            case TipoNota.DobleGolpe:
                if (spriteDobleGolpe != null) sr.sprite = spriteDobleGolpe;
                break;
            case TipoNota.ParryFever:
                if (spriteParryFever != null) sr.sprite = spriteParryFever;
                break;
        }
    }

    void Update()
    {
        if (conductor == null)
        {
            return;
        }

        if (!enRebote)
        {
            float beatsFromHit = beatOfThisNote - conductor.songPositionInBeats;
            float interpolation = 1f - (beatsFromHit / conductor.beatsAdvance);
            transform.position = Vector3.LerpUnclamped(startPos, endPos, interpolation);

            float factorEscala = Mathf.Lerp(escalaInicial, 1f, Mathf.Clamp01(interpolation));
            transform.localScale = escalaOriginal * factorEscala;

            if (interpolation > 1.2f)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            float progreso = (conductor.songPositionInBeats - beatInicioRebote) / duracionReboteBeats;

            if (progreso < 0.5f)
            {
                float tSubida = progreso * 2f;
                transform.position = Vector3.Lerp(posImpacto, posCumbre, tSubida);
                float factorEscala = Mathf.Lerp(1f, 0.55f, tSubida);
                transform.localScale = escalaOriginal * factorEscala;
            }
            else
            {
                float tBajada = (progreso - 0.5f) * 2f;
                transform.position = Vector3.LerpUnclamped(posCumbre, endPos, tBajada);
                float factorEscala = Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(tBajada));
                transform.localScale = escalaOriginal * factorEscala;
            }

            if (progreso > 1.2f)
            {
                Destroy(gameObject);
            }
        }
    }
}
