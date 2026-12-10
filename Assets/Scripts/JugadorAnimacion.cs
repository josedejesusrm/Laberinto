using UnityEngine;

public class JugadorAnimacion : MonoBehaviour
{
    public string idleAbajo = "IdleAbajo";
    public string idleArriba = "IdleArriba";
    public string idleLado = "JugadorIdle";
    public string correrAbajo = "CorrerAbajo";
    public string correrArriba = "CorrerArriba";
    public string correrLado = "CorrerLado";

    public string escudoAbajo = "EscudoAbajo";
    public string escudoArriba = "EscudoArriba";
    public string escudoLado = "EscudoLado";

    // Se usan mientras el jugador acaba de perder una vida (tiempo de invulnerabilidad)
    public string damageIdleAbajo = "DamageIdleAbajo";
    public string damageIdleArriba = "DamageIdleArriba";
    public string damageIdleLado = "DamageIdleLado";
    public string damageCorrerAbajo = "DamageCorrerAbajo";
    public string damageCorrerArriba = "DamageCorrerArriba";
    public string damageCorrerLado = "DamageCorrerLado";

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private string estadoActual;
    private string mirando = "abajo";
    private JugadorSalud salud;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        salud = GetComponent<JugadorSalud>();
    }

    // Update is called once per frame
    void Update()
    {
        if (MenuPausa.juegoPausado) return;
        Vector2 v = rb.linearVelocity;
        bool seMueve = v.sqrMagnitude > 0.01f;

        if (seMueve)
        {
            if (Mathf.Abs(v.x) >= Mathf.Abs(v.y))
            {
                mirando = "lado";
                sr.flipX = v.x < 0;
            }
            else if (v.y > 0)
            {
                mirando = "arriba";
            }
            else
            {
                mirando = "abajo";
            }
        }

        string nuevo;
        if (salud.escudoActivo)
        {
            if (mirando == "lado")
                nuevo = escudoLado;
            else if (mirando == "arriba")
                nuevo = escudoArriba;
            else
                nuevo = escudoAbajo;
        }
        else if (salud.recibiendoDano)
        {
            if (mirando == "lado")
                nuevo = seMueve ? damageCorrerLado : damageIdleLado;
            else if (mirando == "arriba")
                nuevo = seMueve ? damageCorrerArriba : damageIdleArriba;
            else
                nuevo = seMueve ? damageCorrerAbajo : damageIdleAbajo;
        }
        else
        {
            if (mirando == "lado")
                nuevo = seMueve ? correrLado : idleLado;
            else if (mirando == "arriba")
                nuevo = seMueve ? correrArriba : idleArriba;
            else
                nuevo = seMueve ? correrAbajo : idleAbajo;
        }

        if (nuevo != estadoActual)
        {
            animator.Play(nuevo);
            estadoActual = nuevo;
        }
    }
}
