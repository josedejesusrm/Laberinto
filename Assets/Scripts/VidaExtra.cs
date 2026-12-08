using UnityEngine;

public class VidaExtra : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        JugadorSalud salud = collision.GetComponent<JugadorSalud>();
        if (salud != null)
        {
            salud.GanarVida();
            Destroy(gameObject);
        }
    }
}
