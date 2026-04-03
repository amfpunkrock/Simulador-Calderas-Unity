using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/* Script que se encarga de detectar el objeto sobre el que está el ratón y activar y realizar diferentes funciones
 * según el objeto y el botón del ratón que se pulse.
 */

public class CameraRaycast : MonoBehaviour
{
    [SerializeField] float rayDistancia = 100f;//Variable serializada para poder cambiar la distancia del rayo en el inspector.
    Ray ray;//Variable para guardar el rayo.
    RaycastHit hit;//Variable para guardar el objeto que ha chocado con el rayo.
    private int layerMask;//Variable para guardar la capa del objeto que ha chocado con el rayo.

    private void Start()
    {
        layerMask = LayerMask.GetMask("Interactuable");//Variable para guardar la capa del objeto que ha chocado con el rayo.
    }

    void Update()
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);//Lanaza un rayo desde la cámara hacia el objeto sobre el que está ratón.
        if (Physics.Raycast(ray, out hit, rayDistancia, layerMask))//Comprueba si el rayo ha chocado con un objeto de la capa Interactuable.
        {
            if (hit.collider.CompareTag("ObjetoInteractivo") && Input.GetMouseButtonDown(0))//Comprueba si el objeto tiene tag pasado, y si se ha pinchado con el botón izquierdo sobre él.
            {
                hit.collider.transform.GetComponent<ObjetoInteractivo>().ActivarObjeto();//Llama al método ActivarObjeto que está en el script ObjetoInteractivo.
            }
            if (hit.collider.CompareTag("Caldera") && Input.GetMouseButton(1) && Input.GetKey(KeyCode.LeftControl))//Comprueba si el objeto tiene tag pasado, y si se ha pinchado con el botón izquierdo sobre él.
            {
                hit.collider.transform.GetComponent<Caldera>().RotarCaldera();//Llama al método ActivarObjeto que está en el script Caldera.
            }

            if (hit.collider.CompareTag("Caldera") && Input.GetMouseButton(0) && Input.GetKey(KeyCode.LeftControl))//Comprueba si el objeto tiene tag pasado, y si se ha pinchado con el botón derecho sobre él.
            {
                hit.collider.transform.GetComponent<Caldera>().RotacionOrigen();//Llama al método ActivarObjeto que está en el script Caldera.
            }
        }

        Debug.DrawRay(ray.origin, ray.direction * rayDistancia, Color.red);//Dibuja el rayo en la escena para ver si está funcionando, opcional.
    }
}