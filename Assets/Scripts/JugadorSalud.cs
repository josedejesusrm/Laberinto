using UnityEngine;

public class JugadorSalud : MonoBehaviour
{
    public int vidas = 3;
    public int escudoActual = 50;
    public float tiempoInvulnerable = 1f;

    public bool escudoActivo { get; private set; }

    private float proximoDano;
    void Update()
    {
        escudoActivo = Input.GetKey(KeyCode.LeftShift) && escudoActual > 0;
    }

    public void RecibirDano(int puntosEscudo)
    {
        if (Time.time < proximoDano) return;
        proximoDano = Time.time + tiempoInvulnerable;

        if (escudoActivo)
        {
            escudoActual = Mathf.Max(0, escudoActual - puntosEscudo);
        }
        else
        {
            vidas--;
            if (vidas <= 0)
            {
                Debug.Log("GAME OVER");
            }
        }
    }

    public void GanarVida()
    {
        vidas++;
    }
}
