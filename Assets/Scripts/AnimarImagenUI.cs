using UnityEngine;
using UnityEngine.UI;

// Anima una Image de la interfaz (Canvas) cambiando su sprite cada cierto tiempo.
// Se usa en los menús, donde el personaje está dentro del Canvas y no tiene SpriteRenderer.
[RequireComponent(typeof(Image))]
public class AnimarImagenUI : MonoBehaviour
{
    public Sprite[] frames;
    public float tiempoPorFrame = 0.15f;

    private Image imagen;
    private int indice = 0;
    private float siguienteCambio;

    void Start()
    {
        imagen = GetComponent<Image>();
        if (frames.Length > 0)
            imagen.sprite = frames[0];
    }

    void Update()
    {
        if (frames.Length == 0) return;

        // unscaledTime: la animación sigue aunque el juego esté en pausa (Time.timeScale = 0)
        if (Time.unscaledTime >= siguienteCambio)
        {
            siguienteCambio = Time.unscaledTime + tiempoPorFrame;
            indice = (indice + 1) % frames.Length;
            imagen.sprite = frames[indice];
        }
    }
}
