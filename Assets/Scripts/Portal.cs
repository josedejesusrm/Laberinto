using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Salida del nivel. Empieza cerrado y se abre cuando el jugador
// recoge todas las reliquias de la escena.
public class Portal : MonoBehaviour
{
    public string siguienteEscena = "LevelTwoScene";
    public int puntosAlCompletar = 500;
    public float velocidadGiro = 90f;
    public TMP_Text textoObjetivo;

    Scene escenaActual;

    private int totalReliquias;
    private int reliquiasRecogidas;
    private bool abierto;
    private bool usado;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        escenaActual = SceneManager.GetActiveScene();
        totalReliquias = FindObjectsByType<Reliquia>().Length;

        // Si el nivel no tiene reliquias, el portal empieza abierto
        if (totalReliquias == 0)
            Abrir();
        // Si la escena actual es la 1 o la 2
        else if (escenaActual.name == "LevelOneScene" || escenaActual.name == "LevelTwoScene")
            sr.color = new Color(0.4f, 0.4f, 0.4f, 0.5f);   // apagado
        else if (escenaActual.name == "LevelThreeScene")
            sr.enabled = false;
        ActualizarTexto();
    }

    void Update()
    {
        if (!abierto) return;

        // Gira y "respira" cuando está abierto
        transform.Rotate(0, 0, -velocidadGiro * Time.deltaTime);
        float escala = 1f + Mathf.Sin(Time.time * 3f) * 0.08f;
        transform.localScale = new Vector3(escala, escala, 1);
    }

    public void ReliquiaRecogida()
    {
        reliquiasRecogidas++;
        if (reliquiasRecogidas >= totalReliquias)
            Abrir();
        ActualizarTexto();
    }

    void Abrir()
    {
        abierto = true;
        sr.enabled = true;
        sr.color = Color.white;
    }

    void ActualizarTexto()
    {
        if (textoObjetivo == null) return;

        if (abierto)
            textoObjetivo.text = "Objetivo: entra al portal";
        else
            textoObjetivo.text = "Reliquias: " + reliquiasRecogidas + " / " + totalReliquias;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        JugadorSalud salud = collision.GetComponent<JugadorSalud>();
        if (salud == null || salud.muerto || !abierto || usado) return;
        usado = true;

        // Se conservan los puntos, vidas y escudo para el siguiente nivel
        DatosPartida.puntos += puntosAlCompletar;
        DatosPartida.vidas = salud.vidas;
        DatosPartida.escudo = salud.escudoActual;

        if (siguienteEscena == "VictoryScene")
            DatosPartida.GuardarRecord();

        SceneManager.LoadScene(siguienteEscena);
    }
}
