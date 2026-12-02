using System.Collections;
using UnityEngine;

public class TrampaPicos : MonoBehaviour
{
    public Sprite[] frames;
    public float tiempoEscondida = 2f;
    public float tiempoTransicion = 0.2f;
    public float tiempoActiva = 1f;
    public int puntosEscudo = 10;

    private SpriteRenderer sr;
    private bool peligro;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(Ciclo());
    }

    IEnumerator Ciclo()
    {
        while (true)
        {
            peligro = false;
            sr.sprite = frames[0];
            yield return new WaitForSeconds(tiempoEscondida);

            sr.sprite = frames[1];
            yield return new WaitForSeconds (tiempoTransicion);

            sr.sprite = frames[2];
            peligro = true;
            yield return new WaitForSeconds(tiempoActiva);

            peligro = false;
            sr.sprite = frames[1];
            yield return new WaitForSeconds(tiempoTransicion);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!peligro) return;

        JugadorSalud salud = collision.GetComponent<JugadorSalud>();
        if (salud != null)
        {
            salud.RecibirDano(puntosEscudo);
        }
    }
    void Update()
    {
        
    }
}
