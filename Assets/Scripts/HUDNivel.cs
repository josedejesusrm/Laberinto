using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Muestra en el HUD el número del nivel actual. Va en un texto TextMeshPro.
public class HUDNivel : MonoBehaviour
{
    void Start()
    {
        TMP_Text texto = GetComponent<TMP_Text>();
        texto.text = "Nivel " + DatosPartida.NumeroDeNivel(SceneManager.GetActiveScene().name);
    }
}
