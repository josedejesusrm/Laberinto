using UnityEngine;

public class LanzarProyectiles : MonoBehaviour
{
    public GameObject proyectilPrefab;
    public Transform puntoDisparo;
    public float intervalo = 2f;
    
    void Start()
    {
        InvokeRepeating("Disparar", 1f, intervalo);
    }

    void Disparar()
    {
        Instantiate(proyectilPrefab, puntoDisparo.position, puntoDisparo.rotation);
    }
    
}
