using UnityEngine;

// Parte del Núcleo de Luz. Al tocarla, el jugador gana puntos
// y el portal del nivel cuenta una reliquia más.
public class Reliquia : MonoBehaviour
{
    public int puntos = 100;
    public float alturaFlotar = 0.1f;
    public float velocidadFlotar = 2f;

    private Vector3 posicionInicial;
    private Portal portal;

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
            Destroy(gameObject);
        }
    }
}
