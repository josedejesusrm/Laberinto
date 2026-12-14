using UnityEngine;

// Clase estática: sus datos se conservan al cambiar de escena
// porque no pertenecen a ningún objeto de la escena.
public static class DatosPartida
{
    public static string ultimoNivel = "LevelOneScene";
    public static int puntos = 0;

    // Vidas y escudo con los que se entra al siguiente nivel (-1 = usar los del Inspector)
    public static int vidas = -1;
    public static int escudo = -1;

    // Puntos que se tenían al entrar al nivel, para restaurarlos al reintentar
    public static int puntosAlEntrar = 0;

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

    // Número de nivel a partir del nombre de la escena (0 si no es un nivel)
    public static int NumeroDeNivel(string escena)
    {
        if (escena == "LevelOneScene") return 1;
        if (escena == "LevelTwoScene") return 2;
        if (escena == "LevelThreeScene") return 3;
        return 0;
    }

    // Nivel más alto que el jugador ya puede elegir en "Elegir Nivel" (se guarda en el disco)
    public static int NivelDesbloqueado()
    {
        return PlayerPrefs.GetInt("NivelDesbloqueado", 1);
    }

    public static void DesbloquearNivel(int nivel)
    {
        if (nivel > NivelDesbloqueado())
        {
            PlayerPrefs.SetInt("NivelDesbloqueado", nivel);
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
        puntosAlEntrar = 0;
        vidas = -1;
        escudo = -1;
        ultimoNivel = "LevelOneScene";
    }
}
