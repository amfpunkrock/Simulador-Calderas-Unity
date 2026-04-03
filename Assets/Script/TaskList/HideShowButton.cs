// Este script controla el boton para mostrar y ocultar la lista de tareas en el examen.
// Maneja la animacion de deslizamiento de la lista, la activacion inicial de los objetos interactuables,
// y la gestion de la primera interaccion del usuario. Al inicio, desactiva la interaccion con la caldera
// hasta que el usuario comience el examen, y luego permite la interaccion progresiva con las tareas.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class HideShowButton : MonoBehaviour, IPointerDownHandler
{
    // Variables para controlar el estado y la animacion
    public bool isHidden;
    private Camera mainCamera;
    [SerializeField] private AnimationCurve curve;
    [SerializeField] private Vector3 endPosition;
    [SerializeField] private CalderaCollector collector;
    [SerializeField] private Puerta puerta;
    [SerializeField] private TextMeshProUGUI resultadoText;

    [SerializeField] private GameObject rotacionCaldera;

    // Array para almacenar los objetos de las tareas
    public GameObject[] objetosTarea;

    // Control de la primera interaccion
    private bool isFirtTime = false;

    public void Start()
    {
        // Inicializacion de componentes y estado
        mainCamera = Camera.main;
        isHidden = true;

        // Verificacion del collector
        if (collector == null)
        {
            Debug.Log("Collector no está asignado en TaskValidator");
            return;
        }

        // Desactiva la interaccion inicial con los objetos de la caldera
        List<GameObject> objetosCaldera = collector.objetosEnCaldera;

        foreach (GameObject objeto in collector.objetosEnCaldera)
        {
            objeto.GetComponent<InteractuablesExamen>().enabled = false;
        }
        puerta.GetComponent<Puerta>().enabled = false;
        mainCamera.GetComponent<ExamenCameraRayCast>().enabled = false;
    }

    // Maneja el click en el boton para mostrar u ocultar la lista
    public void OnPointerDown(PointerEventData eventData)
    {
        // Configuracion inicial en la primera interaccion
        if (!isFirtTime)
        {
            isFirtTime = true;

            // Busca y configura los objetos de tarea
            objetosTarea = GameObject.FindGameObjectsWithTag("Tarea");

            Debug.Log("Objetos encontrados: " + objetosTarea.Length);

            // Desactiva todas las tareas excepto la primera
            foreach (GameObject objeto in objetosTarea)
            {
                objeto.SetActive(false);
                objeto.GetComponent<TaskChecker>().enabled = false;
            }

            objetosTarea[0].SetActive(true);

            // Activa la interaccion con los objetos de la caldera
            foreach (GameObject objeto in collector.objetosEnCaldera)
            {
                objeto.GetComponent<InteractuablesExamen>().enabled = true;
            }
            puerta.GetComponent<Puerta>().enabled = true;
            mainCamera.GetComponent<ExamenCameraRayCast>().enabled = true;
            resultadoText.text = "Selecciona los objetos en orden correcto";
        }

        // Actualiza la posicion y estado del boton
        endPosition.x *= -1;
        isHidden = !isHidden;

        // Invierte la flecha del boton
        Rect uvRect = transform.Find("HideShowArrow").GetComponentInChildren<RawImage>().uvRect;
        uvRect.width *= -1;
        transform.Find("HideShowArrow").GetComponentInChildren<RawImage>().uvRect = uvRect;

        // Inicia la animacion de deslizamiento
        StartCoroutine(LerpPosition(transform.parent.position, transform.parent.position + endPosition, 0.2f));
    }

    // Corrutina para animar el movimiento de la lista
    IEnumerator LerpPosition(Vector3 start, Vector3 target, float lerpDuration)
    {
        // Desactiva temporalmente la interaccion con el boton
        gameObject.GetComponent<RawImage>().raycastTarget = false;
        float timeElapsed = 0f;

        // Realiza la interpolacion del movimiento
        while(timeElapsed < lerpDuration)
        {
            transform.parent.position = Vector3.Lerp(start, target, curve.Evaluate(timeElapsed / lerpDuration));
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.parent.position = target;
        StartCoroutine(Wait(0.1f));
    }

    // Corrutina para esperar antes de reactivar la interaccion
    IEnumerator Wait(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        gameObject.GetComponent<RawImage>().raycastTarget = true;
    }
}
