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
        textoPuntos.text = "Puntos finales: " + DatosPartida.puntos;
        textoRecord.text = "Mejor puntaje: " + DatosPartida.ObtenerRecord();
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
