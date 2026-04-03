using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class PruebaDrag : MonoBehaviour
{

    //[SerializeField] Fuerza a crear campos privados
    //Creacion de una variable bool para comprobar si el objeto tiene fisicas
    [SerializeField] bool hasPhysics = true;
    //Variable que usaremos para multiplicar la fuerza que se le aplica al objeto al soltarlo
    [SerializeField] float forceMultiplier = 1f;
    //Variable que usaremos para comprobar la distancia minima que se ha arrastrado el objeto para aplicar la fuerza
    [SerializeField] float minDragDistance = 0.1f;
    //Variable que usaremos para asignar la camara
    [SerializeField] Camera cam;

    //Variables que usaremos para guardar la posicion del ratón
    Vector3 mousepos;
    //Variable que usaremos para guardar la posicion inicial del objeto de donde se ha empezado a arrastrar
    Vector3 startpos;
    //Variable que usaremos para guardar el rigidbody del objeto
    Rigidbody rb;
    //Variable que usaremos para guardar la velocidad inicial del Rigidbody
    Vector3 initialVelocity;
    

    private void Start()
    { //Si la camara no esta asignada, asignamos la camara principal
        if (cam == null)
            cam = Camera.main;
        //Si el objeto tiene fisicas, asignamos el rigidbody
        if (hasPhysics)
            rb = GetComponent<Rigidbody>();            
    }
    //Funcion que nos devuelve la posicion del raton
    Vector3 GetMousePos()
    {
        //Devolvemos la posicion del mundo a la posicion de la pantalla
        return cam.WorldToScreenPoint(transform.position);
    }

    private void OnMouseDown()
    {
        //Guardamos la posicion del raton y la posicion inicial del objeto
        mousepos = Input.mousePosition - GetMousePos();
        //Guardamos la posicion inicial del objeto
        startpos = transform.position;
        //Si el objeto tiene fisicas, guardamos la velocidad inicial del objeto
        if (hasPhysics)
        {
            //Dejamos la velocidad del Rigidbody a 0 para evitar movimientos indeseados
            rb.velocity = Vector3.zero;
            
            initialVelocity = rb.velocity;
        }
    }

    private void OnMouseDrag()
    {
        //Actualizar la posicion en base del moviento del raton y el lugar donde se encuentra el objeto
        transform.position = cam.ScreenToWorldPoint(Input.mousePosition - mousepos);
       /* Collider[] colliders = Physics.OverlapSphere(transform.position, RangePosition);
        if (colliders.Length > 1)
        {
           OnMouseUp();
        }
       */
    }

    private void OnMouseUp()
    {
             //Por si no tiene fisicas que no utilice el codigo de abajo
            if (!hasPhysics) return;
            
            
            Vector3 dragDirection = (transform.position - startpos);
            float dragDistance = dragDirection.magnitude;
            if (dragDistance >= minDragDistance && rb.velocity.magnitude <= 1f)
        {
            dragDirection.Normalize();
            rb.AddForce(dragDirection * dragDistance * forceMultiplier, ForceMode.Impulse);
        }
            rb.velocity = initialVelocity;


    }

}