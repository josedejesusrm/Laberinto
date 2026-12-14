using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Cambio de escena con fundido a negro:
//   la pantalla se oscurece -> se carga la escena -> la nueva escena aparece desde negro.
// No hay que ponerlo en ninguna escena: se crea solo la primera vez que se usa
// y sobrevive al cambio de escena (DontDestroyOnLoad).
// Uso: Transicion.CargarEscena("LevelTwoScene");
public class Transicion : MonoBehaviour
{
    public static bool enCurso { get; private set; }

    private static Transicion instancia;
    private Image negro;

    public static void CargarEscena(string escena, float fundidoSalida = 0.8f, float fundidoEntrada = 0.8f)
    {
        if (enCurso) return;
        Crear();
        instancia.StartCoroutine(instancia.Rutina(escena, fundidoSalida, fundidoEntrada));
    }

    static void Crear()
    {
        if (instancia != null) return;

        var go = new GameObject("Transicion", typeof(Canvas), typeof(GraphicRaycaster));
        DontDestroyOnLoad(go);

        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;   // encima de todo (HUD y pausa incluidos)

        var imagenGO = new GameObject("Negro", typeof(RectTransform), typeof(Image));
        imagenGO.transform.SetParent(go.transform, false);
        var rt = imagenGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        instancia = go.AddComponent<Transicion>();
        instancia.negro = imagenGO.GetComponent<Image>();
        instancia.negro.color = new Color(0, 0, 0, 0);
        instancia.negro.raycastTarget = false;
    }

    IEnumerator Rutina(string escena, float fundidoSalida, float fundidoEntrada)
    {
        enCurso = true;
        negro.raycastTarget = true;   // bloquea clics en botones durante la transición

        // Se usa tiempo "unscaled" para que funcione aunque Time.timeScale cambie
        yield return Fundir(0f, 1f, fundidoSalida);

        Time.timeScale = 1f;
        yield return SceneManager.LoadSceneAsync(escena);

        // Un frame para que la nueva escena se acomode (cámara, HUD) antes de mostrarla
        yield return null;

        yield return Fundir(1f, 0f, fundidoEntrada);

        negro.raycastTarget = false;
        enCurso = false;
    }

    IEnumerator Fundir(float desde, float hasta, float duracion)
    {
        for (float t = 0; t < duracion; t += Time.unscaledDeltaTime)
        {
            negro.color = new Color(0, 0, 0, Mathf.Lerp(desde, hasta, t / duracion));
            yield return null;
        }
        negro.color = new Color(0, 0, 0, hasta);
    }
}
