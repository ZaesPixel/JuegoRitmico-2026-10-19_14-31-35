using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class BotonIluminarHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image imagenObjetivo;
    public SpriteRenderer spriteObjetivo;
    public TMP_Text textoObjetivo;
    public GameObject objetoBrillo;

    public Color colorNormal = Color.white;
    public Color colorIluminado = new Color(1f, 0.92f, 0.4f, 1f);
    public float escalaHover = 1.06f;
    public float velocidadTransicion = 14f;

    private Vector3 escalaOriginal;
    private Vector3 escalaDestino;
    private Color colorDestino;

    void Awake()
    {
        if (imagenObjetivo == null) imagenObjetivo = GetComponent<Image>();
        if (spriteObjetivo == null) spriteObjetivo = GetComponent<SpriteRenderer>();
        if (textoObjetivo == null) textoObjetivo = GetComponentInChildren<TMP_Text>();

        escalaOriginal = transform.localScale;
        escalaDestino = escalaOriginal;
        colorDestino = colorNormal;

        if (objetoBrillo != null) objetoBrillo.SetActive(false);
        AplicarColorInmediato(colorNormal);
    }

    void OnEnable()
    {
        escalaDestino = escalaOriginal;
        colorDestino = colorNormal;
        transform.localScale = escalaOriginal;
        if (objetoBrillo != null) objetoBrillo.SetActive(false);
        AplicarColorInmediato(colorNormal);
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, escalaDestino, Time.unscaledDeltaTime * velocidadTransicion);

        if (imagenObjetivo != null)
        {
            imagenObjetivo.color = Color.Lerp(imagenObjetivo.color, colorDestino, Time.unscaledDeltaTime * velocidadTransicion);
        }

        if (spriteObjetivo != null)
        {
            spriteObjetivo.color = Color.Lerp(spriteObjetivo.color, colorDestino, Time.unscaledDeltaTime * velocidadTransicion);
        }

        if (textoObjetivo != null)
        {
            textoObjetivo.color = Color.Lerp(textoObjetivo.color, colorDestino, Time.unscaledDeltaTime * velocidadTransicion);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        escalaDestino = escalaOriginal * escalaHover;
        colorDestino = colorIluminado;
        if (objetoBrillo != null) objetoBrillo.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        escalaDestino = escalaOriginal;
        colorDestino = colorNormal;
        if (objetoBrillo != null) objetoBrillo.SetActive(false);
    }

    void AplicarColorInmediato(Color col)
    {
        if (imagenObjetivo != null) imagenObjetivo.color = col;
        if (spriteObjetivo != null) spriteObjetivo.color = col;
        if (textoObjetivo != null) textoObjetivo.color = col;
    }
}
