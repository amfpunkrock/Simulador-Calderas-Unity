
using UnityEngine;

/// <summary>
/// Controla la animación de mostrar/ocultar el panel de leyenda mediante una transición suave de escala
/// </summary>
public class FolderLegend : MonoBehaviour
{
    // Referencia al panel de la leyenda que se mostrará/ocultará
    public GameObject legendPanel;

    // Velocidad de la animación de escala
    public float speed = 5f;

    // Estado actual del panel (abierto/cerrado)
    private bool isOpen = false;

    // Escala objetivo hacia la que se interpolará
    private Vector3 targetScale;

    /// <summary>
    /// Inicializa el panel oculto (escala 0) al comenzar
    /// </summary>
    void Start()
    {
        // Establece la escala inicial del panel en cero (oculto)
        legendPanel.transform.localScale = Vector3.zero;
        targetScale = Vector3.zero;
    }

    /// <summary>
    /// Alterna el estado del panel entre visible y oculto
    /// </summary>
    public void ToggleLegend()
    {
        // Invierte el estado actual
        isOpen = !isOpen;
        // Establece la escala objetivo: 1 para mostrar, 0 para ocultar
        targetScale = isOpen ? Vector3.one : Vector3.zero;
    }

    /// <summary>
    /// Actualiza la escala del panel interpolando suavemente hacia la escala objetivo
    /// </summary>
    void Update()
    {
        // Interpola linealmente la escala actual hacia la escala objetivo
        legendPanel.transform.localScale = Vector3.Lerp(
            legendPanel.transform.localScale,  // Escala actual
            targetScale,                       // Escala objetivo
            Time.deltaTime * speed             // Factor de interpolación basado en el tiempo
        );
    }
}
