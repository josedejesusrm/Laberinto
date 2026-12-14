using UnityEngine;
using UnityEngine.UI;

// Control de volumen general del juego.
// Puede ir en un Slider (Min 0, Max 1), en un botón de silencio que llama a AlternarSilencio(),
// o en los dos. El volumen se guarda con PlayerPrefs, así se conserva al cerrar el juego.
public class ControlVolumen : MonoBehaviour
{
    public Slider slider;   // si está vacío se usa el Slider del mismo objeto (si tiene)

    [Header("Botón de silencio (opcional)")]
    public Image iconoBoton;          // Image del botón; si está vacío se usa la del mismo objeto
    public Sprite spriteConSonido;    // ActivarSonido
    public Sprite spriteSilencio;     // MutearSonido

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
        if (iconoBoton == null)
            iconoBoton = GetComponent<Image>();

        if (slider != null)
        {
            slider.SetValueWithoutNotify(AudioListener.volume);
            slider.onValueChanged.AddListener(CambiarVolumen);
        }
        ActualizarIcono();
    }

    public void CambiarVolumen(float valor)
    {
        AudioListener.volume = valor;
        PlayerPrefs.SetFloat("Volumen", valor);
        if (valor > 0f)
            PlayerPrefs.SetFloat("VolumenAntesDeSilencio", valor);
        PlayerPrefs.Save();
        ActualizarIcono();
    }

    // Silencia, o regresa al volumen que había antes de silenciar
    public void AlternarSilencio()
    {
        float nuevo = AudioListener.volume > 0f ? 0f : PlayerPrefs.GetFloat("VolumenAntesDeSilencio", 1f);
        CambiarVolumen(nuevo);
        if (slider != null)
            slider.SetValueWithoutNotify(nuevo);
    }

    // El botón muestra la bocina tachada si está en silencio
    void ActualizarIcono()
    {
        if (iconoBoton == null || spriteConSonido == null || spriteSilencio == null) return;
        iconoBoton.sprite = AudioListener.volume > 0f ? spriteConSonido : spriteSilencio;
    }
}
