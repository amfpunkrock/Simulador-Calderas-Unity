using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements; // Este namespace no se usa en este script. Puede eliminarse si no es necesario.

// Clase que controla una puerta que se abre y cierra al hacer clic sobre ella.
public class Puerta : MonoBehaviour
{
    // Velocidad a la que se moverá la puerta.
    [SerializeField] float velocidad = 0.5f;

    // Posiciones para la puerta cerrada y abierta.
    public Vector3 posicionCerrada;
    public Vector3 posicionAbierta;

    // Posición objetivo a la que se moverá la puerta.
    private Vector3 objetivo;

    // Indica si la puerta está abierta o no.
    public bool abierta = false;

    // Método que se llama al iniciar el juego.
    void Start()
    {
        // Guarda la posición inicial como la posición cerrada.
        posicionCerrada = transform.localPosition;

        // Define la posición abierta elevando la puerta 0.7 unidades hacia arriba.
        posicionAbierta = transform.localPosition + Vector3.up * 0.7f;

        // El objetivo inicial es mantener la puerta cerrada.
        objetivo = posicionCerrada;
    }

    // Método que se llama en cada frame.
    void Update()
    {
        // Si la posición actual no es igual al objetivo, mueve la puerta hacia el objetivo.
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, objetivo, velocidad * Time.deltaTime);
    }

    // Método que se llama cuando el mouse está sobre el objeto.
    private void OnMouseOver()
    {
        // Si se hace clic izquierdo del mouse...
        if (Input.GetMouseButtonDown(0))
        {
            if (!abierta) // Si la puerta está cerrada...
            {
                // Establece la posición objetivo como la posición abierta.
                objetivo = posicionAbierta;

                // Inicia una corrutina que marcará la puerta como abierta después de un delay.
                StartCoroutine(AbrirConDelay());
            }
            else // Si la puerta ya está abierta...
            {
                // Establece la posición objetivo como la posición cerrada.
                objetivo = posicionCerrada;

                // Marca la puerta como cerrada de inmediato.
                abierta = false;
            }
        }
    }

    // Corrutina que espera 1 segundo antes de marcar la puerta como abierta.
    IEnumerator AbrirConDelay()
    {
        yield return new WaitForSeconds(1f);
        abierta = true;
    }
}



//Este script controla una puerta en Unity que se abre y se cierra al hacer clic sobre ella con el mouse.
//Al iniciarse, guarda la posición inicial como la posición cerrada y define la posición abierta como 0.7 unidades más arriba.

//Al hacer clic sobre la puerta:

//Si está cerrada, comienza a moverse hacia la posición abierta y, después de 1 segundo, se marca como abierta.

//Si está abierta, se cierra inmediatamente al volver a su posición original.