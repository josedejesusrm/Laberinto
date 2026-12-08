using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PantallaVictoria : MonoBehaviour
{
    public TMP_Text textoPuntos;
    public TMP_Text textoRecord;

    void Start()
    {
        DatosPartida.GuardarRecord();
        textoPuntos.text = "Puntuación final: " + DatosPartida.puntos;
        textoRecord.text = "Récord: " + DatosPartida.ObtenerRecord();
    }

    public void JugarDeNuevo()
    {
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("LevelOneScene");
    }

    public void IrAlMenu()
    {
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("WelcomeScene");
    }
}
