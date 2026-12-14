using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Pantalla de inicio: botones Jugar, Instrucciones, Creditos y Salir,
// y el mejor puntaje guardado.
public class WelcomeScript : MonoBehaviour
{
    public TMP_Text textoRecord;   // opcional

    void Start()
    {
        if (textoRecord != null)
            textoRecord.text = "Mejor puntaje: " + DatosPartida.ObtenerRecord();
    }

    // Botón PLAY!
    public void OnButtonClick()
    {
        SceneManager.LoadScene("SelectLevelScene");
    }

    // Botones Instrucciones y Creditos: muestran su panel
    public void AbrirPanel(GameObject panel)
    {
        panel.SetActive(true);
    }

    // Botón Cerrar de cada panel
    public void CerrarPanel(GameObject panel)
    {
        panel.SetActive(false);
    }

    // Botón Salir: cierra el juego (en el editor detiene el modo Play)
    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
