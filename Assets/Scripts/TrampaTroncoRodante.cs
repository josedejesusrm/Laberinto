using UnityEngine;
using UnityEngine.Tilemaps;

public class TroncoRodante : MonoBehaviour
{
    public float velocidad = 3f;
    public int puntosEscudo = 5;
    public Sprite[] frames;
    public float tiempoPorFrame = 0.1f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private int direccion = 1;
    private int indice = 0;
    private float siguienteCambio;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.linearVelocity = transform.right * velocidad * direccion;
    }

    
    void Update()
    {
        if(Time.time >= siguienteCambio)
        {
            siguienteCambio = Time.time + tiempoPorFrame;
            indice = (indice + direccion + frames.Length) % frames.Length;
            sr.sprite = frames[indice];
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        JugadorSalud salud = collision.GetComponent<JugadorSalud>();
        if(salud != null)
        {
            salud.RecibirDano(puntosEscudo);
        }
        else if(collision.GetComponent<TilemapCollider2D>() != null)
        {
            direccion = -direccion;
            rb.linearVelocity = transform.right * velocidad * direccion;
        }
    }
}
