using UnityEngine;

public class TemblorPopup : MonoBehaviour
{
    public float intensidadX = 4f;
    public float intensidadY = 4f;
    public float frecuencia = 35f;
    public bool usarRuidoSuave = true;

    private RectTransform rectTransform;
    private Vector2 posicionInicial;
    private float semillaX;
    private float semillaY;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        semillaX = Random.Range(0f, 100f);
        semillaY = Random.Range(0f, 100f);
    }

    void OnEnable()
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        posicionInicial = rectTransform.anchoredPosition;
    }

    void OnDisable()
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = posicionInicial;
        }
    }

    void Update()
    {
        if (rectTransform == null) return;

        float offsetX = 0f;
        float offsetY = 0f;

        if (usarRuidoSuave)
        {
            float tiempo = Time.unscaledTime * frecuencia;
            offsetX = (Mathf.PerlinNoise(semillaX, tiempo) * 2f - 1f) * intensidadX;
            offsetY = (Mathf.PerlinNoise(semillaY, tiempo) * 2f - 1f) * intensidadY;
        }
        else
        {
            offsetX = Random.Range(-intensidadX, intensidadX);
            offsetY = Random.Range(-intensidadY, intensidadY);
        }

        rectTransform.anchoredPosition = posicionInicial + new Vector2(offsetX, offsetY);
    }
}
