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
        SceneManager.LoadScene(DatosPartida.ultimoNivel);
    }

    public void IrAlMenu()
    {
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("WelcomeScene");
    }
}
