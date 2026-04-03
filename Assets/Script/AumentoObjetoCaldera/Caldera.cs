using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/* Script que se encarga de rotar y hacer zoom sobre el conjunto completo de la caldera.
 * El script se activa al mantener pulsada la tecla Control izquierda.
 * Se puede rotar el objeto con el rat�n y hacer zoom con la rueda del rat�n.
 * Tambi�n se puede devolver el objeto a su rotaci�n inicial.
 */
public class Caldera : MonoBehaviour
{
    [SerializeField] float velocidadRotacion = 4f; // Variable para la velocidad de rotaci�n.
    [SerializeField] float velocidadZoom = 350f; // Variable para la velocidad de zoom.
    private float zoomMax; // Variable para la distancia m�xima de zoom.
    private float zoomMin = 80;// Variable para la distancia m�nima de zoom.
    private Vector3 posicionInicial; // Variable para guardar la posici�n inicial del objeto.
    private BoxCollider collider; // Variable para el collider del objeto.
    private Quaternion rotacionInicial; // Variable para guardar la rotaci�n inicial del objeto.

    void Start() 
    {
        posicionInicial = transform.position; // Guarda la posici�n original.
        collider = GetComponent<BoxCollider>(); // Guarda el collider del objeto.
        collider.enabled = false; // Desactiva el collider al inicio.
        zoomMax = Vector3.Distance(Camera.main.transform.position, transform.position); // Guarda la distancia m�xima de zoom.
        rotacionInicial = transform.rotation; // Guarda la rotaci�n inicial del objeto.

    }
    void Update() 
    {
        collider.enabled = Input.GetKey(KeyCode.LeftControl); // Activa el collider solo si se mantiene la tecla Control izquierda.
        ZoomCaldera(); // Llama al m�todo para hacer zoom.

    }
    public void RotarCaldera() // M�todo para rotar la caldera con el rat�n, se activa al mantener pulsada la tecla Control izquierda, condici�n dada en el Update.
    {
        float movimientoX = Input.GetAxis("Mouse X") * velocidadRotacion; // Variable que detecta y guarda el movimiento del rat�n en X.
        float movimientoY = Input.GetAxis("Mouse Y") * velocidadRotacion; // Variable que detecta y guarda el movimiento del rat�n en Y.
        transform.Rotate(Vector3.down, movimientoX, Space.World); // Rota el objeto en el eje Y.
        transform.Rotate(Camera.main.transform.right, movimientoY, Space.World); // Rota el objeto en el eje X de la c�mara.
    }
    public void ZoomCaldera() // M�todo para hacer zoom sobre el objeto caldera, se activa al mantener pulsada la tecla Control izquierda, condici�n dada en el Update.
    {
        if (Input.GetKey(KeyCode.LeftControl)) // Comprueba si se mantiene pulsada la tecla Control izquierda.
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel"); // Variable que detecta y guarda el movimiento de la rueda del rat�n.
            if (Mathf.Abs(scroll) > 0.01f) // Para evitar movimientos involuntarios de la rueda.
            {
                Vector3 direccion = Camera.main.transform.forward; // Direcci�n a la que queremos que se haga el zoom.

                float distanciaActual = Vector3.Distance(Camera.main.transform.position, transform.position); // Calcula la distancia entre la c�mara y el objeto.
                float nuevaDistancia = distanciaActual - scroll * velocidadZoom; // Calcula la nueva posici�n de la c�mara.
                nuevaDistancia = Mathf.Clamp(nuevaDistancia, zoomMin, zoomMax); // Limita la distancia m�xima y m�nima de zoom.
                transform.position = Camera.main.transform.position + direccion * nuevaDistancia; // Cambia la posici�n del objeto.
            }
        }
    }
    public void RotacionOrigen() // M�todo para devolver el objeto a su rotaci�n inicial. Este m�todo es llamado desde otros Scripts: CameraRaycast, ExamenCameraRaycast y TaskValidator.
    {
        transform.rotation = rotacionInicial; // Devuelve al objeto a la rotaci�n inicial.
    }
}
