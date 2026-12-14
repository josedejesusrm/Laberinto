using System.Collections;
using UnityEngine;
using TMPro;

// Letrero que aparece unos segundos en pantalla y se desvanece solo.
// Va en un objeto del Canvas con un CanvasGroup (se agrega solo) y un texto TMP dentro.
// Uso desde otro script: aviso.Mostrar("¡El portal se ha abierto!");
[RequireComponent(typeof(CanvasGroup))]
public class AvisoTemporal : MonoBehaviour
{
    public TMP_Text texto;               // si está vacío se busca en los hijos
    public float duracionEntrada = 0.3f;
    public float duracionVisible = 2f;
    public float duracionSalida = 0.6f;
    public float escalaInicial = 1.4f;   // entra un poco más grande y se encoge a su tamaño
    public AudioSource sonido;           // opcional

    private CanvasGroup grupo;
    private Coroutine animacion;

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        if (texto == null)
            texto = GetComponentInChildren<TMP_Text>(true);

        // Empieza invisible y sin bloquear clics
        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
    }

    public void Mostrar(string mensaje)
    {
        if (texto != null && !string.IsNullOrEmpty(mensaje))
            texto.text = mensaje;
        if (sonido != null)
            sonido.Play();

        if (animacion != null)
            StopCoroutine(animacion);
        animacion = StartCoroutine(Animar());
    }

    IEnumerator Animar()
    {
        // Entrada: aparece y se encoge a su tamaño normal
        for (float t = 0; t < duracionEntrada; t += Time.deltaTime)
        {
            float p = t / duracionEntrada;
            grupo.alpha = p;
            float escala = Mathf.Lerp(escalaInicial, 1f, p);
            transform.localScale = new Vector3(escala, escala, 1);
            yield return null;
        }
        grupo.alpha = 1f;
        transform.localScale = Vector3.one;

        // Visible (usa el tiempo del juego: si se pausa, el aviso también espera)
        yield return new WaitForSeconds(duracionVisible);

        // Salida: se desvanece
        for (float t = 0; t < duracionSalida; t += Time.deltaTime)
        {
            grupo.alpha = 1f - t / duracionSalida;
            yield return null;
        }
        grupo.alpha = 0f;
        animacion = null;
    }
}
