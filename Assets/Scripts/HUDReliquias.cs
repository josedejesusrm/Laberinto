using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Muestra un ícono de reliquia por cada reliquia del nivel.
// Las que faltan se ven en gris y las recogidas con su color normal.
// Al final puede ir un ícono del portal: gris mientras está cerrado,
// y en color, latiendo y girando, cuando se abre.
// Va en un contenedor con Horizontal Layout Group; el Portal le avisa cuántas se han recogido.
public class HUDReliquias : MonoBehaviour
{
    public Image iconoPlantilla;
    public Color colorPendiente = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color colorRecogida = Color.white;

    [Header("Ícono del portal (opcional)")]
    public Image iconoPortal;
    public float velocidadGiroPortal = 90f;
    public float intensidadLatido = 0.15f;   // cuánto crece al latir (0.15 = 15 %)
    public float velocidadLatido = 4f;

    private List<Image> iconos = new List<Image>();
    private bool portalAbierto;

    void Awake()
    {
        // El portal empieza cerrado
        if (iconoPortal != null)
            iconoPortal.color = colorPendiente;
    }

    // Crea los íconos (lo llama el Portal al iniciar el nivel)
    public void Crear(int total)
    {
        if (iconoPlantilla == null || iconos.Count > 0) return;

        iconos.Add(iconoPlantilla);
        for (int i = 1; i < total; i++)
        {
            Image copia = Instantiate(iconoPlantilla, iconoPlantilla.transform.parent);
            copia.name = iconoPlantilla.name + " (" + i + ")";
            iconos.Add(copia);
        }

        // Si el nivel no tiene reliquias, no se muestra ninguno
        iconoPlantilla.gameObject.SetActive(total > 0);

        // El ícono del portal siempre va al final de la fila
        if (iconoPortal != null && iconoPortal.transform.parent == iconoPlantilla.transform.parent)
            iconoPortal.transform.SetAsLastSibling();
    }

    public void Actualizar(int recogidas)
    {
        for (int i = 0; i < iconos.Count; i++)
            iconos[i].color = i < recogidas ? colorRecogida : colorPendiente;
    }

    // Lo llama el Portal cuando se abre
    public void PortalAbierto()
    {
        portalAbierto = true;
        if (iconoPortal != null)
            iconoPortal.color = colorRecogida;
    }

    void Update()
    {
        if (!portalAbierto || iconoPortal == null) return;

        // Gira y late, igual que el portal del mapa
        iconoPortal.rectTransform.Rotate(0, 0, -velocidadGiroPortal * Time.deltaTime);
        float escala = 1f + Mathf.Sin(Time.time * velocidadLatido) * intensidadLatido;
        iconoPortal.rectTransform.localScale = new Vector3(escala, escala, 1);
    }
}
