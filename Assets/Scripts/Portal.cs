using System.Collections;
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
    public HUDReliquias hudReliquias;   // si está vacío se busca en la escena
    public AvisoTemporal aviso;         // si está vacío se busca en la escena
    public FlechaPortal flecha;         // si está vacío se busca en la escena
    public string mensajeAbierto = "¡El portal se ha abierto!";
    public AudioSource transportando;

    [Header("Transición al entrar")]
    public float duracionAbsorcion = 1f;       // segundos que tarda el jugador en "entrar" al portal
    public float velocidadGiroJugador = 360f;  // giro del jugador mientras entra
    public float duracionFundido = 0.8f;       // segundos del fundido a negro (y del regreso desde negro)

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

        if (hudReliquias == null)
            hudReliquias = FindAnyObjectByType<HUDReliquias>();
        if (hudReliquias != null)
            hudReliquias.Crear(totalReliquias);
        if (aviso == null)
            aviso = FindAnyObjectByType<AvisoTemporal>(FindObjectsInactive.Include);
        if (flecha == null)
            flecha = FindAnyObjectByType<FlechaPortal>(FindObjectsInactive.Include);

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

        // Avisar al jugador: ícono del HUD, letrero temporal y flecha hacia la salida
        if (hudReliquias != null)
            hudReliquias.PortalAbierto();
        if (flecha != null)
            flecha.Activar(transform);
        // El letrero solo sale si se abrió por juntar reliquias (no al iniciar un nivel sin reliquias)
        if (aviso != null && totalReliquias > 0)
            aviso.Mostrar(mensajeAbierto);
    }

    void ActualizarTexto()
    {
        // Íconos de reliquias (gris = pendiente, color normal = recogida)
        if (hudReliquias != null)
            hudReliquias.Actualizar(reliquiasRecogidas);

        if (textoObjetivo == null) return;

        if (abierto)
            textoObjetivo.text = "Objetivo: entra al portal";
        else if (hudReliquias != null)
            textoObjetivo.text = "Reliquias:";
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
        else
            DatosPartida.DesbloquearNivel(DatosPartida.NumeroDeNivel(siguienteEscena));

        StartCoroutine(EntrarAlPortal(salud));
    }

    // El jugador es "absorbido" por el portal (se mueve al centro, gira y se encoge)
    // y después la pantalla se funde a negro y se carga el siguiente nivel.
    IEnumerator EntrarAlPortal(JugadorSalud salud)
    {
        GameObject jugador = salud.gameObject;

        // El jugador deja de moverse y ya no puede recibir daño (sin collider las trampas no lo detectan)
        jugador.GetComponent<JugadorMovimiento>().enabled = false;
        Rigidbody2D rbJugador = jugador.GetComponent<Rigidbody2D>();
        rbJugador.linearVelocity = Vector2.zero;
        rbJugador.simulated = false;
        jugador.GetComponent<Collider2D>().enabled = false;


        Vector3 posInicial = jugador.transform.position;
        Vector3 escalaInicial = jugador.transform.localScale;

        transportando.Play();
        for (float t = 0; t < duracionAbsorcion; t += Time.deltaTime)
        {
            float p = t / duracionAbsorcion;
            Vector3 destino = new Vector3(transform.position.x, transform.position.y, posInicial.z);
            jugador.transform.position = Vector3.Lerp(posInicial, destino, p);
            jugador.transform.localScale = Vector3.Lerp(escalaInicial, Vector3.zero, p);
            jugador.transform.Rotate(0, 0, -velocidadGiroJugador * Time.deltaTime);
            yield return null;
        }
        jugador.transform.localScale = Vector3.zero;

        Transicion.CargarEscena(siguienteEscena, duracionFundido, duracionFundido);
    }
}
