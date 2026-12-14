using UnityEngine;

// Sonidos del jugador. Va en el objeto Jugador junto con 3 componentes Audio Source:
//  - sonidoCaminar:     suena mientras el jugador se mueve (en loop).
//  - sonidoEscudo:      empieza al activar el escudo y se detiene al soltarlo.
//  - sonidoPierdeVida:  suena una vez cada vez que el jugador pierde una vida.
public class JugadorSonidos : MonoBehaviour
{
    public AudioSource sonidoCaminar;
    public AudioSource sonidoEscudo;
    public AudioSource sonidoPierdeVida;
    public AudioSource sonidoPierdeUltimaVida;

    private Rigidbody2D rb;
    private JugadorSalud salud;
    private bool escudoAntes;
    private int vidasAntes;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        salud = GetComponent<JugadorSalud>();
        vidasAntes = salud.vidas;
    }

    void Update()
    {
        // Durante la pausa todo el audio ya está detenido (AudioListener.pause en MenuPausa)
        if (MenuPausa.juegoPausado) return;

        // ---- Caminar: suena solo mientras hay movimiento
        bool seMueve = rb.linearVelocity.sqrMagnitude > 0.01f && !salud.muerto;
        if (sonidoCaminar != null)
        {
            if (seMueve && !sonidoCaminar.isPlaying)
                sonidoCaminar.Play();
            else if (!seMueve && sonidoCaminar.isPlaying)
                sonidoCaminar.Stop();
        }

        // ---- Escudo: suena al activarlo y se corta al soltarlo
        if (sonidoEscudo != null)
        {
            if (salud.escudoActivo && !escudoAntes)
                sonidoEscudo.Play();
            else if (!salud.escudoActivo && escudoAntes)
                sonidoEscudo.Stop();
        }
        escudoAntes = salud.escudoActivo;

        // ---- Perder vida: si hay menos vidas que en el frame anterior
        if (salud.vidas < vidasAntes && sonidoPierdeVida != null && sonidoPierdeUltimaVida != null)
        {
            if (salud.vidas == 0)
                sonidoPierdeUltimaVida.Play();
            else
                sonidoPierdeVida.Play();
        }
        vidasAntes = salud.vidas;
    }
}
