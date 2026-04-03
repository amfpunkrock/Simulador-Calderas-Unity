using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MisionesUI : MonoBehaviour
{
    public Text misionPrefab;  // Prefab de texto para las misiones (arrástralo aquí en el Inspector)
    public Transform content;  // Contenedor donde se agregarán las misiones en la UI (Content dentro de ScrollView)
    public GestorMisiones gestorMisiones;
    public Text textoMisiones;

    // Panel de la ventana flotante
    public GameObject ventanaMisiones;

    void Start()
    {
        // Actualiza las misiones al inicio
        ActualizarMisiones();
    }

    

    public void ActualizarMisiones()
    {
        // Limpiar las misiones actuales de la lista
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);  // Eliminar los objetos anteriores
        }

        // Crear una lista de misiones y agregarlas a la UI
        foreach (Mision mision in gestorMisiones.misiones)
        {
            // Instanciar el prefab de texto para cada misión
            Text nuevoTexto = Instantiate(misionPrefab, content);

            // Configurar el texto
            string estado = mision.completada ? "Completada" : "Pendiente";
            nuevoTexto.text = $"{mision.nombre}: {estado}";  // Mostrar nombre y estado de la misión

            if(estado == "Completada")
            {
                nuevoTexto.color = Color.green;
            }
        }
    }

    // Método para activar o desactivar la ventana de misiones (mostrar/ocultar)
    public void ToggleVentanaMisiones()
    {
        // Alternar visibilidad de la ventana de misiones
        ventanaMisiones.SetActive(!ventanaMisiones.activeSelf);
    }
    void Update()
    {
        // Mostrar solo la misión activa
        if (gestorMisiones.indiceMisionActual < gestorMisiones.misiones.Count)
        {
            Mision m = gestorMisiones.misiones[gestorMisiones.indiceMisionActual];
            string estado = m.completada ? "Completada" : "Pendiente";
            Debug.Log($"Misión: {m.nombre} - Estado: {estado}");
            textoMisiones.text = $"{m.nombre}: {m.progreso}/{m.progresoMaximo} - {estado}";
        }
        else
        {
            textoMisiones.text = "¡Todas las misiones completadas!";
        }

        // Actualizar las misiones en la UI
       ActualizarMisiones();

    }
}
