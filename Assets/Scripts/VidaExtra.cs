using System.Collections;
using UnityEngine;

public class VidaExtra : MonoBehaviour
{
    public AudioSource recogerVidaExtra;
    void OnTriggerEnter2D(Collider2D collision)
    {
        JugadorSalud salud = collision.GetComponent<JugadorSalud>();
        if (salud != null)
            salud.GanarVida();
        StartCoroutine(playVidaExtraObtained());
    }
    IEnumerator playVidaExtraObtained()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        if (recogerVidaExtra != null)
        {
            recogerVidaExtra.Play();
            while (recogerVidaExtra.isPlaying)
                yield return null;
        }

        Destroy(gameObject);
    }
}
