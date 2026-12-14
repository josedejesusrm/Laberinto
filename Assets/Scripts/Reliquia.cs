using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

// Parte del Núcleo de Luz. Al tocarla, el jugador gana puntos
// y el portal del nivel cuenta una reliquia más.
public class Reliquia : MonoBehaviour
{
    public int puntos = 100;
    public float alturaFlotar = 0.1f;
    public float velocidadFlotar = 2f;

    private Vector3 posicionInicial;
    private Portal portal;

    public AudioSource sonidoRecogerRelic;

    void Start()
    {
        posicionInicial = transform.position;
        portal = FindAnyObjectByType<Portal>();
    }

    void Update()
    {
        // Sube y baja suavemente para que se note que se puede recoger
        float desplazamiento = Mathf.Sin(Time.time * velocidadFlotar) * alturaFlotar;
        transform.position = posicionInicial + new Vector3(0, desplazamiento, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        JugadorSalud salud = collision.GetComponent<JugadorSalud>();
        if (salud != null && !salud.muerto)
        {
            DatosPartida.puntos += puntos;
            if (portal != null)
                portal.ReliquiaRecogida();

            StartCoroutine(playRelicObtained());
        }
    }

    // La reliquia desaparece de inmediato, pero el objeto se destruye hasta que
    // termina el sonido (si se destruye antes, su AudioSource se corta al instante).
    IEnumerator playRelicObtained()
    {
        // Se oculta y deja de detectar al jugador para no recogerla dos veces
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        if (sonidoRecogerRelic != null)
        {
            sonidoRecogerRelic.Play();
            while (sonidoRecogerRelic.isPlaying)
                yield return null;
        }

        Destroy(gameObject);
    }
}
