using UnityEngine;
using UnityEngine.SceneManagement;

public class JugadorSalud : MonoBehaviour
{
    public int vidas = 3;
    public int vidasMaximas = 5;
    public int escudoActual = 50;
    public float tiempoInvulnerable = 1f;
    public float esperaAntesDeDerrota = 1f;

    public bool escudoActivo { get; private set; }
    public bool muerto { get; private set; }

    private float proximoDano;

    void Start()
    {
        // Se guarda el nivel actual para que la pantalla de derrota sepa cuál reiniciar
        DatosPartida.ultimoNivel = SceneManager.GetActiveScene().name;
    }

    void Update()
    {
        escudoActivo = !muerto && Input.GetKey(KeyCode.LeftShift) && escudoActual > 0;
    }

    public void RecibirDano(int puntosEscudo)
    {
        if (muerto) return;
        if (Time.time < proximoDano) return;
        proximoDano = Time.time + tiempoInvulnerable;

        if (escudoActivo)
        {
            escudoActual = Mathf.Max(0, escudoActual - puntosEscudo);
        }
        else
        {
            vidas--;
            Debug.Log("Daño recibido. Vidas restantes: " + vidas);
            if (vidas <= 0)
            {
                vidas = 0;
                Morir();
            }
        }
    }

    public void GanarVida()
    {
        vidas = Mathf.Min(vidas + 1, vidasMaximas);
    }

    void Morir()
    {
        muerto = true;

        // El jugador deja de moverse
        GetComponent<JugadorMovimiento>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        // Después de una pequeña espera se muestra la pantalla de derrota
        Invoke("IrAPantallaDerrota", esperaAntesDeDerrota);
    }

    void IrAPantallaDerrota()
    {
        DatosPartida.GuardarRecord();
        SceneManager.LoadScene("GameOverScene");
    }
}
