using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mision
{
    public string nombre;
    public string descripcion;
    public bool completada;
    public int progreso;
    public int progresoMaximo;

    // Constructor que inicializa la misión
    public Mision(string nombre, string descripcion, int progresoMaximo)
    // Inicializa la misión con un nombre, descripción y progreso máximo
    {
        this.nombre = nombre;
        this.descripcion = descripcion;
        this.completada = false;
        this.progreso = 0;
        this.progresoMaximo = progresoMaximo;
        // Aquí puedes agregar lógica adicional para inicializar la misión, como establecer objetivos o recompensas
    }

    // Método para actualizar el progreso de la misión

    public void ActualizarProgreso(int cantidad)
    // Actualiza el progreso de la misión
    {
        progreso += cantidad;
        if (progreso >= progresoMaximo)
        // Si el progreso alcanza o supera el máximo, marca la misión como completada
        {
            progreso = progresoMaximo;
            completada = true;
            // Aquí puedes agregar lógica adicional para manejar la misión completada, como recompensas o notificaciones al jugador
        }
    }
}
