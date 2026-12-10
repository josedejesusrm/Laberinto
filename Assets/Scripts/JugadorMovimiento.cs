using UnityEngine;

public class JugadorMovimiento : MonoBehaviour
{
    public float velocidad = 3f;

    private Rigidbody2D rb;
    private Vector2 direccion;
    private JugadorSalud salud;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        salud = GetComponent<JugadorSalud>();
    }

    void Update()
    {
        if (MenuPausa.juegoPausado) return;
        direccion.x = Input.GetAxisRaw("Horizontal");
        direccion.y = Input.GetAxisRaw("Vertical");
        direccion = direccion.normalized;
    }

    void FixedUpdate()
    {
        if (salud.escudoActivo)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = direccion * velocidad;
        }
    }
}
