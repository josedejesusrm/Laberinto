using UnityEngine;
using UnityEngine.Tilemaps;

public class Proyectil : MonoBehaviour
{
    public float velocidad = 5f;
    public int puntosEscudo = 3;
    public float tiempoDeVida = 6f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * velocidad;
        Destroy(gameObject, tiempoDeVida);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        JugadorSalud salud = collision.GetComponent<JugadorSalud>();
        if(salud != null)
        {
            salud.RecibirDano(puntosEscudo);
            Destroy(gameObject);
        }
        else if (collision.GetComponent<TilemapCollider2D>() != null)
        {
            Destroy(gameObject);
        }
    }
}
