using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectLevel : MonoBehaviour
{
    // Si están vacíos se buscan por nombre en la escena
    public Button botonNivel2;
    public Button botonNivel3;

    void Start()
    {
        if (botonNivel2 == null)
            botonNivel2 = BuscarBoton("btnSecondLevel");
        if (botonNivel3 == null)
            botonNivel3 = BuscarBoton("btnThirdLevel");

        // Un nivel solo se puede elegir si ya se terminó el anterior,
        // así la victoria solo se alcanza después de completar los tres niveles
        int desbloqueado = DatosPartida.NivelDesbloqueado();
        if (botonNivel2 != null)
            botonNivel2.interactable = desbloqueado >= 2;
        if (botonNivel3 != null)
            botonNivel3.interactable = desbloqueado >= 3;
    }

    Button BuscarBoton(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        return go != null ? go.GetComponent<Button>() : null;
    }

    public void OnButtonClickFirstLvl()
    {
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("LevelOneScene");
    }
    public void OnButtonClickSecondLvl()
    {
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("LevelTwoScene");
    }
    public void OnButtonClickThirdLvl()
    {
        DatosPartida.ReiniciarPartida();
        SceneManager.LoadScene("LevelThreeScene");
    }
    public void OnButtonClickWelcomeScene()
    {
        SceneManager.LoadScene("WelcomeScene");
    }
}
