using UnityEngine;

// Clase estática: sus datos se conservan al cambiar de escena
// porque no pertenecen a ningún objeto de la escena.
public static class DatosPartida
{
    public static string ultimoNivel = "LevelOneScene";
    public static int puntos = 0;

    // Guarda el puntaje más alto en el disco con PlayerPrefs
    // para que se conserve aunque se cierre el juego.
    public static void GuardarRecord()
    {
        if (puntos > ObtenerRecord())
        {
            PlayerPrefs.SetInt("Record", puntos);
            PlayerPrefs.Save();
        }
    }

    public static int ObtenerRecord()
    {
        return PlayerPrefs.GetInt("Record", 0);
    }

    public static void ReiniciarPartida()
    {
        puntos = 0;
        ultimoNivel = "LevelOneScene";
    }
}
