using UnityEngine;
using UnityEngine.UI;

// Control de volumen general del juego. Va en un Slider (Min 0, Max 1).
// Opcional: un botón de silencio que llama a AlternarSilencio().
// El volumen se guarda con PlayerPrefs, así se conserva al cerrar el juego.
public class ControlVolumen : MonoBehaviour
{
    public Slider slider;   // si está vacío se usa el Slider del mismo objeto

    // Se ejecuta solo al iniciar el juego, antes de cargar la primera escena
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CargarVolumen()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("Volumen", 1f);
    }

    void Start()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
        if (slider != null)
        {
            slider.SetValueWithoutNotify(AudioListener.volume);
            slider.onValueChanged.AddListener(CambiarVolumen);
        }
    }

    public void CambiarVolumen(float valor)
    {
        AudioListener.volume = valor;
        PlayerPrefs.SetFloat("Volumen", valor);
        PlayerPrefs.Save();
    }

    // Silencia o regresa el volumen a 1
    public void AlternarSilencio()
    {
        float nuevo = AudioListener.volume > 0f ? 0f : 1f;
        CambiarVolumen(nuevo);
        if (slider != null)
            slider.SetValueWithoutNotify(nuevo);
    }
}
