// Este script maneja la interaccion del usuario con objetos en la escena mediante raycast desde la camara.
// Permite interactuar con objetos interactivos y rotar una caldera usando diferentes combinaciones de teclas y clicks del raton.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExamenCameraRayCast : MonoBehaviour
{
    // Distancia maxima del rayo que se lanza desde la camara
    [SerializeField] float rayDistancia = 100f;
    // Variable que almacena el rayo
    Ray ray;
    // Almacena la informacion del objeto golpeado por el rayo
    RaycastHit hit;
    // Mascara de capa para filtrar con que objetos puede interactuar el rayo
    private int layerMask;

    private void Start()
    {
        // Configura la mascara para detectar solo objetos en la capa "Interactuable"
        layerMask = LayerMask.GetMask("Interactuable");
    }

    void Update()
    {
        // Crea un rayo desde la camara hacia la posicion del mouse
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        // Verifica si el rayo golpea algun objeto en la capa especificada
        if (Physics.Raycast(ray, out hit, rayDistancia, layerMask))
        {
            // Si el objeto es interactivo y se hace click izquierdo, activa el objeto
            if (hit.collider.CompareTag("ObjetoInteractivo") && Input.GetMouseButtonDown(0))
            {
                hit.collider.transform.GetComponent<InteractuablesExamen>().ActivarObjeto();
            }
            // Si el objeto es una caldera y se mantiene Control + click derecho, rota la caldera
            if (hit.collider.CompareTag("Caldera") && Input.GetMouseButton(1) && Input.GetKey(KeyCode.LeftControl))
            {
                hit.collider.transform.GetComponent<Caldera>().RotarCaldera();
            }
            // Si el objeto es una caldera y se mantiene Control + click izquierdo, devuelve la caldera a su rotacion original
            if (hit.collider.CompareTag("Caldera") && Input.GetMouseButton(0) && Input.GetKey(KeyCode.LeftControl))
            {
                hit.collider.transform.GetComponent<Caldera>().RotacionOrigen();
            }
        }
        
        // Dibuja el rayo en la ventana del editor para facilitar la depuracion
        Debug.DrawRay(ray.origin, ray.direction * rayDistancia, Color.red);
    } 
}
