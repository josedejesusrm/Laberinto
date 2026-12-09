using UnityEngine;
using TMPro;

public class HUDVidas : MonoBehaviour
{
    public JugadorSalud jugador;
    public TMP_Text textoVidas;

    void Start()
    {
        // Si no se asignaron en el Inspector, se buscan automáticamente
        if (jugador == null)
            jugador = FindFirstObjectByType<JugadorSalud>();
        if (textoVidas == null)
            textoVidas = GetComponent<TMP_Text>();
    }

    void Update()
    {
        textoVidas.text = "Vidas: " + jugador.vidas + "   Escudo: " + jugador.escudoActual
                         + "   Puntos: " + DatosPartida.puntos;
    }
}
