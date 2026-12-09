using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PantallaDerrota : MonoBehaviour
{
    public TMP_Text textoPuntos;

    void Start()
    {
        textoPuntos.text = "Puntos: " + DatosPartida.puntos;
    }

    public void Reintentar()
    {
        // Se quitan los puntos ganados en el intento perdido
        DatosPartida.puntos = DatosPartida.puntosAlEntrar;
        SceneManager.LoadScene(DatosPartida.ultimoNivel);
    }

    public void IrAlMenu()
    {
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("WelcomeScene");
    }
}
