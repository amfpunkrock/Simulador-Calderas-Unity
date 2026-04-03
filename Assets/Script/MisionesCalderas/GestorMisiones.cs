using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestorMisiones : MonoBehaviour
{
    public List<Mision> misiones; 
    public int indiceMisionActual = 0;  // Indice de la misión actual
    //Variable para cambiar de color cuando completemos la mision
    private Color colorVerde = Color.green;

    void Start()
    {
        //Crear lista de Misiones
        misiones = new List<Mision>
        {
            new Mision("Seleccione quemador caldera", "Enciende la caldera en la planta", 1),
            new Mision("Seleccione intercambiador de calor", "Asegúrate de que la caldera esté funcionando correctamente", 1),
            new Mision("Seleccione circuito de humos", "Asegúrate de que la caldera esté funcionando correctamente", 1),
            new Mision("Seleccione bomba de circulación", "Asegúrate de que la caldera esté funcionando correctamente", 1),
            new Mision("Seleccione vaso de expansión", "Asegúrate de que la caldera esté funcionando correctamente", 1),
            new Mision("Seleccione válvula de seguridad", "Asegúrate de que la caldera esté funcionando correctamente", 1),

            // Añade más misiones aquí si es necesario
        };
        MostrarMisiones(); // Para mostrar las misiones al inicio (opcional)
    }

    void Update()
    {
        // Aquí puedes añadir condiciones para cambiar misiones si fuera necesario
    }

    // Método para actualizar el progreso de una misión específica
    public void ActualizarMision(string nombreMision, int cantidad)
    {
        
        Mision mision = misiones.Find(m => m.nombre == nombreMision);
        if (mision != null)
        {
            mision.ActualizarProgreso(cantidad);
            if (mision.completada)
            {
                Debug.Log($"Misión completada: {mision.nombre}");
                DesactivarMisionActual();  // Desactivar la misión actual
                StartCoroutine(ActivarSiguienteMisionConRetraso(1f));  // Retraso de 1 segundo antes de activar la siguiente misión
            }
        }
    }

    // Método para desactivar la misión actual (la misión completada)
    private void DesactivarMisionActual()
    {
        if (indiceMisionActual < misiones.Count)
        {
            misiones[indiceMisionActual].completada = true;
            Debug.Log($"Misión '{misiones[indiceMisionActual].nombre}' completada y eliminada.");
        }
    }

    // Corutina para activar la siguiente misión después de un retraso de 1 segundo
    private IEnumerator ActivarSiguienteMisionConRetraso(float retraso)
    {
        yield return new WaitForSeconds(retraso);  // Espera el tiempo dado (en este caso 1 segundo)

        ActivarSiguienteMision();  // Luego activa la siguiente misión
    }

    // Método para activar la siguiente misión
    private void ActivarSiguienteMision()
    {
        indiceMisionActual++;

        if (indiceMisionActual < misiones.Count)
        {
            // Activar la siguiente misión (se puede expandir según lo que necesites)
            Debug.Log($"Misión siguiente: {misiones[indiceMisionActual].nombre}");
        }
        else
        {
            Debug.Log("Todas las misiones completadas.");
        }
    }

    // Método para mostrar las misiones al jugador en consola
    public void MostrarMisiones()
    {        
        for (int i = 0; i < misiones.Count; i++)
        {
            string estado = misiones[i].completada ? "Completada" : "Pendiente";
            Debug.Log($"{misiones[i].nombre}: {misiones[i].progreso}/{misiones[i].progresoMaximo} - {estado}");
        }
    }
}
