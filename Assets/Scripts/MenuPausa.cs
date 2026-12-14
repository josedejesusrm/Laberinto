using UnityEngine;
using UnityEngine.SceneManagement;

// Pausa el juego con Escape / P o con el botón de pausa del HUD.
// Pausar = Time.timeScale = 0: se detienen la física, las animaciones, los Invoke,
// las corrutinas con WaitForSeconds y todo lo que use Time.deltaTime / Time.time.
public class MenuPausa : MonoBehaviour
{
    // Otros scripts (por ejemplo el jugador) lo consultan para no leer el teclado durante la pausa
    public static bool juegoPausado { get; private set; }

    public GameObject panelPausa;

    private JugadorSalud jugador;

    void Start()
    {
        jugador = FindAnyObjectByType<JugadorSalud>();
        Reanudar();   // toda escena empieza sin pausa
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (juegoPausado)
                Reanudar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        // No se pausa si el jugador ya murió (va camino a la pantalla de derrota)
        if (jugador != null && jugador.muerto) return;
        // Tampoco durante el fundido a negro entre niveles
        if (Transicion.enCurso) return;

        juegoPausado = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (panelPausa != null)
            panelPausa.SetActive(true);
    }

    public void Reanudar()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (panelPausa != null)
            panelPausa.SetActive(false);
    }

    public void ReiniciarNivel()
    {
        Reanudar();
        // Igual que en la pantalla de derrota: se quitan los puntos ganados en este intento
        DatosPartida.puntos = DatosPartida.puntosAlEntrar;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToNiveles()
    {
        Reanudar();
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("SelectLevelScene");
    }

    // Seguridad: si la escena se cierra estando en pausa, el tiempo no se queda congelado
    void OnDestroy()
    {
        if (juegoPausado)
        {
            juegoPausado = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}
