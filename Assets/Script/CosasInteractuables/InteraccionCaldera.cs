using UnityEngine;
using UnityEngine.Windows;
using Input = UnityEngine.Input;

public class InteraccionCaldera : MonoBehaviour
{
    public GestorMisiones gestorMisiones;

    private void OnMouseOver()
    {

        if (Input.GetMouseButtonDown(1))
        {
            // Si la misión actual es "Encender caldera", se actualiza el progreso
            gestorMisiones.ActualizarMision("Seleccione quemador caldera", 1);
            Debug.Log("La caldera ha sido encendida.");
        }
    }
}