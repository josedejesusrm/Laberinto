using UnityEngine;
using UnityEngine.UI;

// Flecha en el borde de la pantalla que apunta hacia un objetivo (el portal).
// Se oculta cuando el objetivo ya se ve en la cámara.
// Va en una Image dentro del Canvas del HUD. El Portal la activa al abrirse.
[RequireComponent(typeof(Image))]
public class FlechaPortal : MonoBehaviour
{
    public float margen = 60f;          // distancia (en píxeles) al borde de la pantalla
    public float anguloSprite = 0f;     // 0 si el dibujo de la flecha apunta a la derecha; 90 si apunta hacia arriba, etc.
    public float distanciaRebote = 8f;  // la flecha "empuja" hacia el objetivo para llamar la atención
    public float velocidadRebote = 6f;

    private Transform objetivo;
    private Image imagen;
    private RectTransform rt;
    private RectTransform padre;
    private Canvas canvas;

    void Awake()
    {
        imagen = GetComponent<Image>();
        rt = (RectTransform)transform;
        padre = (RectTransform)transform.parent;
        canvas = GetComponentInParent<Canvas>();
        imagen.enabled = false;   // oculta hasta que el portal se abra
    }

    // Lo llama el Portal al abrirse
    public void Activar(Transform nuevoObjetivo)
    {
        objetivo = nuevoObjetivo;
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (objetivo == null || cam == null)
        {
            imagen.enabled = false;
            return;
        }

        Vector3 enPantalla = cam.WorldToScreenPoint(objetivo.position);
        Vector2 centro = new Vector2(Screen.width, Screen.height) * 0.5f;
        Vector2 dir = (Vector2)enPantalla - centro;

        // ¿Cuánto hay que "encoger" la dirección para que quede dentro del rectángulo con margen?
        float medioAncho = centro.x - margen;
        float medioAlto = centro.y - margen;
        float k = Mathf.Min(
            Mathf.Abs(dir.x) > 0.001f ? medioAncho / Mathf.Abs(dir.x) : float.MaxValue,
            Mathf.Abs(dir.y) > 0.001f ? medioAlto / Mathf.Abs(dir.y) : float.MaxValue);

        // k >= 1 significa que el objetivo ya está dentro de la pantalla: no hace falta flecha
        if (k >= 1f)
        {
            imagen.enabled = false;
            return;
        }
        imagen.enabled = true;

        Vector2 direccion = dir.normalized;
        float rebote = Mathf.Sin(Time.time * velocidadRebote) * distanciaRebote;
        Vector2 posPantalla = centro + dir * k + direccion * rebote;

        // De coordenadas de pantalla a coordenadas del Canvas
        Camera camCanvas = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, posPantalla, camCanvas, out Vector2 local))
            rt.localPosition = local;

        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rt.localRotation = Quaternion.Euler(0, 0, angulo - anguloSprite);
    }
}
