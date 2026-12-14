using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// HUD del jugador: las vidas se muestran como corazones animados,
// el escudo como una barra de progreso y los puntos como texto.
public class HUDVidas : MonoBehaviour
{
    public JugadorSalud jugador;
    public TMP_Text textoVidas;

    // Un corazón (Image con AnimarImagenUI) dentro de un contenedor con Horizontal Layout Group.
    // Al iniciar se copia hasta tener tantos corazones como vidasMaximas.
    public Image corazonPlantilla;

    [Header("Barra de escudo")]
    // Image con Image Type = Filled, Fill Method = Horizontal, Fill Origin = Left
    public Image barraEscudo;
    // Texto opcional encima de la barra, por ejemplo "35/50"
    public TMP_Text textoBarraEscudo;
    public Color colorNormal = new Color(0.2f, 0.5f, 1f);
    public Color colorActivo = new Color(0.55f, 0.85f, 1f);   // mientras se mantiene Shift
    public Color colorBajo = new Color(0.9f, 0.2f, 0.2f);     // cuando queda poco escudo
    [Range(0f, 1f)] public float porcentajeBajo = 0.25f;
    public float velocidadBarra = 1.5f;   // qué tan rápido baja/sube la barra (barra completa por segundo)

    private List<GameObject> corazones = new List<GameObject>();

    void Start()
    {
        // Si no se asignaron en el Inspector, se buscan automáticamente
        if (jugador == null)
            jugador = FindAnyObjectByType<JugadorSalud>();
        if (textoVidas == null)
            textoVidas = GetComponent<TMP_Text>();

        if (corazonPlantilla != null)
        {
            corazones.Add(corazonPlantilla.gameObject);
            for (int i = 1; i < jugador.vidasMaximas; i++)
            {
                GameObject copia = Instantiate(corazonPlantilla.gameObject, corazonPlantilla.transform.parent);
                copia.name = corazonPlantilla.name + " (" + i + ")";
                corazones.Add(copia);
            }
        }

        // La barra empieza directamente en su valor, sin animación
        if (barraEscudo != null)
            barraEscudo.fillAmount = PorcentajeEscudo();
    }

    void Update()
    {
        // Se muestran tantos corazones como vidas tenga el jugador
        for (int i = 0; i < corazones.Count; i++)
            corazones[i].SetActive(i < jugador.vidas);

        ActualizarBarraEscudo();

        if (barraEscudo != null)
            textoVidas.text = "Vidas:\nEscudo:\nPuntos: " + DatosPartida.puntos;
        else if (corazones.Count > 0)
            textoVidas.text = "Vidas:\nEscudo: " + jugador.escudoActual
                             + "   Puntos: " + DatosPartida.puntos;
    }

    void ActualizarBarraEscudo()
    {
        if (barraEscudo == null) return;

        float objetivo = PorcentajeEscudo();

        // Bajada suave: la barra se desliza hacia el valor real en lugar de saltar
        barraEscudo.fillAmount = Mathf.MoveTowards(barraEscudo.fillAmount, objetivo,
                                                   velocidadBarra * Time.deltaTime);

        // Color: más claro mientras se usa, rojo si queda poco, azul normal
        if (jugador.escudoActivo)
            barraEscudo.color = colorActivo;
        else if (objetivo <= porcentajeBajo)
            barraEscudo.color = colorBajo;
        else
            barraEscudo.color = colorNormal;

        if (textoBarraEscudo != null)
            textoBarraEscudo.text = jugador.escudoActual + "/" + jugador.escudoMaximo;
    }

    float PorcentajeEscudo()
    {
        if (jugador.escudoMaximo <= 0) return 0f;
        return Mathf.Clamp01((float)jugador.escudoActual / jugador.escudoMaximo);
    }
}
