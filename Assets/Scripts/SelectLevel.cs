using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectLevel : MonoBehaviour
{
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
