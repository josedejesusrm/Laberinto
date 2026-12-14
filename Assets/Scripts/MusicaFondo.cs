using UnityEngine;

// Música de fondo de una escena. Va en un objeto con un Audio Source (con su clip).
// Si la siguiente escena usa la misma canción (por ejemplo, del inicio a Elegir Nivel),
// la música sigue sonando sin empezar de nuevo. Si usa otra, se cambia.
[RequireComponent(typeof(AudioSource))]
public class MusicaFondo : MonoBehaviour
{
    private static MusicaFondo actual;
    private AudioSource fuente;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();

        // Ya está sonando la misma canción desde la escena anterior: se queda la anterior
        if (actual != null && actual.fuente.clip == fuente.clip)
        {
            Destroy(gameObject);
            return;
        }

        // Es otra canción: se quita la anterior
        if (actual != null)
            Destroy(actual.gameObject);

        actual = this;
        DontDestroyOnLoad(gameObject);   // sigue viva al cambiar de escena
        if (!fuente.isPlaying)
            fuente.Play();
    }
}
