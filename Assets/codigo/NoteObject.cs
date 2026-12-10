using UnityEngine;

public enum TipoNota
{
    Normal,
    CambioCarril,
    DobleGolpe,
    ParryFever,
    NotaCongelada,
    NotaFalsaDron
}

public class NoteObject : MonoBehaviour
{
    public float beatOfThisNote;
    public Conductor conductor;
    public Vector3 startPos;
    public Vector3 endPos;
    public bool fueGolpeada = false;
    private bool missRegistrado = false;

    public GameObject prefabEfectoGolpe;

    public TipoNota tipo = TipoNota.Normal;
    public TipoNota tipoOriginal = TipoNota.Normal;
    public int carrilActual;
    public int golpesRestantes = 1;

    public float escalaInicial = 0.15f;
    public float offsetVerticalRobots = 0.35f;
    private Vector3 escalaOriginal;
    private float escalaCumbre = 1f;

    public Sprite spriteNormal;
    public Sprite spriteCambioCarril;
    public Sprite spriteDobleGolpe;
    public Sprite spriteParryFever;
    public Sprite spriteCongelada;
    public Sprite spriteFalsaDron;

    private bool enRebote = false;
    private float beatInicioRebote;
    private float duracionReboteBeats;
    private Vector3 posImpacto;
    private Vector3 posCumbre;
    private SpriteRenderer sr;

    private bool yaSeCongelo = false;
    private bool estaCongelada = false;
    private float tiempoFinCongelacion = 0f;
    private float beatCongelado = 0f;
    private float beatsDespuesDeCongelar = 0f;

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

    public void Initialize(float beat, Conductor cond, int lane, TipoNota tipoInicial)
    {
        beatOfThisNote = beat;
        conductor = cond;
        carrilActual = lane;
        tipo = tipoInicial;
        tipoOriginal = tipoInicial;
        fueGolpeada = false;
        missRegistrado = false;

        escalaOriginal = transform.localScale;
        transform.localScale = escalaOriginal * escalaInicial;

        if (cond != null && cond.spawnPoints != null && cond.hitZones != null &&
            lane >= 0 && lane < cond.spawnPoints.Length && lane < cond.hitZones.Length)
        {
            startPos = cond.spawnPoints[lane].position;
            endPos = cond.hitZones[lane].position;
            transform.position = startPos;
        }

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
        if (conductor == null || conductor.spawnPoints == null || conductor.hitZones == null)
        {
            return;
        }

        if (nuevoCarril < 0 || nuevoCarril >= conductor.spawnPoints.Length || nuevoCarril >= conductor.hitZones.Length)
        {
            return;
        }

        enRebote = true;
        fueGolpeada = false;
        missRegistrado = false;
        beatInicioRebote = conductor.songPositionInBeats;
        duracionReboteBeats = beatsExtra;
        beatOfThisNote = beatInicioRebote + beatsExtra;

        posImpacto = transform.position;
        carrilActual = nuevoCarril;
        startPos = conductor.spawnPoints[nuevoCarril].position;
        endPos = conductor.hitZones[nuevoCarril].position;
        posCumbre = Vector3.Lerp(startPos, endPos, alturaRetorno);
        escalaCumbre = Mathf.Lerp(escalaInicial, 1f, Mathf.Clamp01(alturaRetorno));

        tipo = TipoNota.Normal;
        ActualizarFigura();
    }

    void NotificarMissUnaVez()
    {
        if (missRegistrado || fueGolpeada || tipo == TipoNota.NotaFalsaDron || conductor == null) return;
        missRegistrado = true;
        conductor.RegistrarMiss();
    }

    void ActualizarFigura()
    {
        if (sr == null) return;

        switch (tipo)
        {
            case TipoNota.Normal:
                if (spriteNormal != null) sr.sprite = spriteNormal;
                sr.color = Color.white;
                break;
            case TipoNota.CambioCarril:
                if (spriteCambioCarril != null) sr.sprite = spriteCambioCarril;
                sr.color = spriteCambioCarril != null ? Color.white : Color.magenta;
                break;
            case TipoNota.DobleGolpe:
                if (spriteDobleGolpe != null) sr.sprite = spriteDobleGolpe;
                sr.color = spriteDobleGolpe != null ? Color.white : new Color(0.2f, 0.6f, 1f);
                break;
            case TipoNota.ParryFever:
                if (spriteParryFever != null) sr.sprite = spriteParryFever;
                sr.color = spriteParryFever != null ? Color.white : Color.yellow;
                break;
            case TipoNota.NotaCongelada:
                if (spriteCongelada != null) sr.sprite = spriteCongelada;
                sr.color = spriteCongelada != null ? Color.white : new Color(0.5f, 0.95f, 1f);
                break;
            case TipoNota.NotaFalsaDron:
                if (spriteFalsaDron != null) sr.sprite = spriteFalsaDron;
                sr.color = spriteFalsaDron != null ? Color.white : new Color(1f, 0.25f, 0.25f);
                break;
        }
    }

    public void ReproducirEfectoGolpe()
    {
        if (prefabEfectoGolpe != null)
        {
            GameObject efecto = Instantiate(prefabEfectoGolpe, transform.position, transform.rotation);
            efecto.transform.localScale = transform.localScale;
        }
    }

    void Update()
    {
        if (conductor == null || conductor.isPaused) return;

        if (tipo == TipoNota.NotaCongelada && !enRebote)
        {
            ActualizarNotaCongelada();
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
                NotificarMissUnaVez();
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
                float factorEscala = Mathf.Lerp(1f, escalaCumbre, tSubida);
                transform.localScale = escalaOriginal * factorEscala;
            }
            else
            {
                float tBajada = (progreso - 0.5f) * 2f;
                transform.position = Vector3.LerpUnclamped(posCumbre, endPos, tBajada);
                float factorEscala = Mathf.Lerp(escalaCumbre, 1f, Mathf.Clamp01(tBajada));
                transform.localScale = escalaOriginal * factorEscala;
            }

            if (progreso > 1.2f)
            {
                NotificarMissUnaVez();
                Destroy(gameObject);
            }
        }
    }

    void ActualizarNotaCongelada()
    {
        if (conductor == null) return;

        float beatsFromHit = beatOfThisNote - conductor.songPositionInBeats;
        float interpolationBase = 1f - (beatsFromHit / conductor.beatsAdvance);

        if (!yaSeCongelo && interpolationBase >= conductor.progresoCongelacionMarlena)
        {
            yaSeCongelo = true;
            estaCongelada = true;
            tiempoFinCongelacion = Time.time + conductor.duracionCongelacionMarlena;
            beatCongelado = conductor.songPositionInBeats;
            beatsDespuesDeCongelar = beatOfThisNote - beatCongelado;
            if (sr != null) sr.color = Color.white;
        }

        if (estaCongelada)
        {
            if (Time.time >= tiempoFinCongelacion)
            {
                estaCongelada = false;
                if (sr != null) sr.color = new Color(0.2f, 0.8f, 1f);
            }
            return;
        }

        float interpolationFinal = interpolationBase;
        if (yaSeCongelo)
        {
            float progresoInicial = conductor.progresoCongelacionMarlena;
            float tRestante = Mathf.Clamp01((conductor.songPositionInBeats - beatCongelado) / Mathf.Max(0.05f, beatsDespuesDeCongelar));
            interpolationFinal = Mathf.LerpUnclamped(progresoInicial, 1f, tRestante);
            if (conductor.songPositionInBeats > beatOfThisNote)
            {
                float extra = (conductor.songPositionInBeats - beatOfThisNote) / Mathf.Max(0.05f, beatsDespuesDeCongelar);
                interpolationFinal = 1f + extra;
            }
        }

        transform.position = Vector3.LerpUnclamped(startPos, endPos, interpolationFinal);
        float factorEscala = Mathf.Lerp(escalaInicial, 1f, Mathf.Clamp01(interpolationFinal));
        transform.localScale = escalaOriginal * factorEscala;

        if (interpolationFinal > 1.2f)
        {
            NotificarMissUnaVez();
            Destroy(gameObject);
        }
    }
}