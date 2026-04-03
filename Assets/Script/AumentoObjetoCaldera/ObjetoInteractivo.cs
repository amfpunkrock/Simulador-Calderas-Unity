using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

/* Script que se encarga de mover un objeto a primer plano y rotarlo, además de hacer zoom sobre él.
 * El script se activa al hacer clic izquierdo sobre el objeto.
 * Se puede rotar el objeto con el ratón y hacer zoom con la rueda del ratón.
 * También se puede devolver el objeto a su posición original.
 * Cuando hay un obejto en primer plano, no se puede mover otro objeto a primer plano hasta que se devuelva el objeto actual a su posición original.
 */
public class ObjetoInteractivo : MonoBehaviour
{
    [SerializeField] private float velocidadMovimiento = 5f;//Variable serializada para poder cambiar la velocidad del movimiento de atracción en el inspector.
    [SerializeField] private float velocidadRotacion = 4f;//Variable serializada para poder cambiar la velocidad de rotación en el inspector.
    [SerializeField] private float velocidadZoom = 100f;//Variable serializada para poder cambiar la velocidad de zoom en el inspector.
    [SerializeField] private Puerta puerta;//Variable que hace referencia al script puerta. Se utiliza para comprobar si la puerta está abierta o cerrada. Se asigna en el inspector.

    private static ObjetoInteractivo primerPlano = null;//Variable estática para saber si hay un objeto en primer plano o no. Se utiliza para evitar que se muevan varios objetos a la vez.

    private bool moviendo = false; //Variable para saber si el objeto se ha movido o no.
    public bool enPrimerPlano = false;//Variable para saber si el objeto está en primer plano o no.
    private Vector3 posicionInicial;//Variable para guardar la posición inicial del objeto.
    private Vector3 posicionObjetivo;//Variable para guardar la posición objetivo del objeto.
    private Quaternion rotacionInicial;//Variable para guardar la rotación inicial del objeto.
    private Camera camara;
    private ToolTip toolTip;//Variable para guardar el script de la herramienta.

    private void Start()
    {
        posicionInicial = transform.localPosition;//Guarda la posición original.
        rotacionInicial = transform.localRotation;//Guarda la rotación original.
        camara = Camera.main;//Guarda la cámara principal.
        toolTip = GetComponent<ToolTip>();//Obtiene el componente ToolTip del objeto.

        if (puerta == null)//Si la variable puerta del Inspector no tiene el objeto asignado.
        {
            puerta = GameObject.FindObjectOfType<Puerta>();//Busca el objeto de tipo Puerta en la escena y lo asigna a la variable puerta.
        }
    }
    public void ActivarObjeto()
    {
        if (puerta.abierta) // accede directamente a la variable heredada
        {
            if (!enPrimerPlano)//Si no está en primer plano, lo mueve a la posición de la cámara.
            {
                if (primerPlano != null)//Comprueba si hay un objeto en primer plano, si lo hay no hace nada.
                {
                    return;
                }
                posicionObjetivo = camara.transform.position + camara.transform.forward * 50f;//Atrae hacia la cámara y lo deja a las unidades que se le pase.
                enPrimerPlano = true;//Cambia el estado a primer plano.
                primerPlano = this;//Asigna el objeto a la variable estática para que no se pueda mover otro objeto a primer plano.
                toolTip.MostrarTooltipEnPrimerPlano();//Llama al método para mostrar el tooltip en primer plano.
            }
            else
            {
                posicionObjetivo = posicionInicial;//Si está en primer plano, lo mueve a la posición original.
                enPrimerPlano = false;//Cambia el estado a no primer plano.
                primerPlano = null;//Limpia la variable estática para que se pueda mover otro objeto a primer plano.
                toolTip.OcultarTooltipEnPrimerPlano();//Llama al método para ocultar el tooltip en primer plano.
            }

            moviendo = true;
        }
        else
        {
            Debug.Log("No se puede activar el objeto porque la puerta está cerrada.");
        }
    }
    private void Update()
    {
        if (moviendo)
        {
            transform.position = Vector3.Lerp(transform.position, posicionObjetivo, velocidadMovimiento);//Mueve el objeto a la posición objetivo.

            if (Vector3.Distance(transform.position, posicionObjetivo) < 0.05f) //Comprueba si la distancia entre la posición actual y la posición objetivo es menor que 0.05f, si está muy cerca no lo atrae.
            {
                transform.position = posicionObjetivo;//Coloca el objeto en la posición objetivo.
                moviendo = false;//Cambia el estado a no moviendo.
                if (!enPrimerPlano)//Si no está en primer plano, lo coloca en la posición original.
                {
                    transform.localRotation = rotacionInicial;// Coloca el objeto en la rotación original.
                    transform.localPosition = posicionInicial;//Coloca el objeto en la posicion original.
                }
            }

        }

        if (enPrimerPlano)
        {
            rotar();//Llama al método para rotar el objeto.
            zoom();//Llama al método para hacer zoom en el objeto.
        }


    }

    private void rotar()//Método para rotar el objeto.
    {
        if (Input.GetMouseButton(1))//Si se mantiene el botón derecho del ratón.
        {
            float movimientoY = Input.GetAxis("Mouse Y") * velocidadRotacion;//Variable que detecta y gurda el movimiento del ratón en Y.
            float movimientoX = Input.GetAxis("Mouse X") * velocidadRotacion;//Variable que detecta y guarda el movimiento del ratón en X.
            transform.Rotate(Vector3.down, movimientoX, Space.World);//Rota el objeto sobre el eje Y.
            transform.Rotate(camara.transform.right, movimientoY, Space.World);//Rota el objeto sobre el eje X.
        }
    }
    private void zoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");//Variable que detecta y gurada el movimeinto de la rueda.
        if (Mathf.Abs(scroll) > 0.01f)//Para evitar movimiento involuntarios de la rueda.
        {
            Vector3 direccion = Camera.main.transform.forward;//Dirección a la que queremos que se haga el zoom.
            Vector3 nuevaPosicion = transform.position + direccion * scroll * velocidadZoom;//Variable que gurada el cálculo de la nueva posición.
            float distanciaActual = Vector3.Distance(Camera.main.transform.position, nuevaPosicion);//Calcula la distancia entre la cámara y el objeto.
            if (distanciaActual > 20f && distanciaActual < 65f)//Limita la actucaión del zoom.
            {
                transform.position = nuevaPosicion; //Aplicación del zoom.
            }
        }
    }
    public static ObjetoInteractivo ObtenerObjetoEnPrimerPlano()//Método para obtener el objeto en primer plano.
    {
        return primerPlano;
    }
}