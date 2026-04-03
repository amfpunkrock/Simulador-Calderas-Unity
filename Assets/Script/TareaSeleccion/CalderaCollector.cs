// Este script se encarga de recopilar todos los objetos que son hijos del objeto caldera en la escena.
// Elimina el componente ObjetoInteractivo si existe y agrega el componente InteractuablesExamen si no lo tiene.
// Los objetos recopilados se almacenan en una lista para su uso posterior en el juego.

using System.Collections.Generic;
using UnityEngine;

public class CalderaCollector : MonoBehaviour
{
    // Variable serializada que almacena el nombre del objeto caldera a buscar
    [SerializeField]
    [Tooltip("Nombre del objeto caldera que se buscará en la escena")]
    private string caldera = "caldera";

    // Lista que almacena todos los objetos hijos encontrados
    public List<GameObject> objetosEnCaldera = new List<GameObject>();

    // Variable que guarda la cantidad de objetos encontrados
    public int objetosEnCalderaCount;

    // Metodo que se ejecuta al iniciar el juego, antes que Start
    void Awake()
    {
        // Busca el objeto caldera en la escena por su nombre
        GameObject calderaObj = GameObject.Find(caldera);

        if (calderaObj != null) // Si encuentra el objeto caldera
        {
            // Recorre todos los objetos hijos del objeto caldera
            foreach (Transform hijo in calderaObj.transform)
            {
                // Si el objeto tiene el componente ObjetoInteractivo, lo elimina
                if(hijo.gameObject.GetComponent<ObjetoInteractivo>() != null){
                    Destroy(hijo.gameObject.GetComponent<ObjetoInteractivo>());   
                }

                // Si el objeto no tiene el componente InteractuablesExamen, lo agrega
                if(hijo.gameObject.GetComponent<InteractuablesExamen>() == null){
                    hijo.gameObject.AddComponent<InteractuablesExamen>();
                }

                // Agrega el objeto a la lista de objetos en caldera
                objetosEnCaldera.Add(hijo.gameObject);
            }
            // Guarda la cantidad total de objetos encontrados
            objetosEnCalderaCount = objetosEnCaldera.Count;
        }
        else
        {
            // Si no encuentra el objeto caldera, muestra un mensaje de advertencia
            Debug.LogWarning("No se encontró un objeto llamado '" + caldera + "' en la escena.");
        }
    }
}