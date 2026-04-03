// Este script maneja la flecha de navegacion "siguiente" en una interfaz de lista de tareas.
// Permite navegar entre paginas, gestiona la animacion de las flechas y el movimiento de las paginas,
// y actualiza la visibilidad de los elementos de la tarea en cada pagina.

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ArrowNext : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    // Referencias a otros componentes necesarios
    public PageManager pageManager; // Gestor de paginas
    private Vector3 initialScale; // Escala inicial de la flecha
    public GameObject pageCount; // Objeto que muestra el numero de pagina
    public GameObject arrowPrev; // Referencia a la flecha anterior
    public PaperInstantiator paperInstantiator; // Instanciador de paginas
    public float lerpDutarion; // Duracion de la animacion de movimiento

    [SerializeField] private AnimationCurve curve; // Curva de animacion para el movimiento

    // Inicializacion cuando el objeto se activa
    void OnEnable()
    {
        initialScale = new Vector3(1, 1, 1);
        transform.localScale = initialScale;
    }

    // Aumenta la escala de la flecha cuando el raton pasa por encima
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale += new Vector3(0.2f, 0.2f, 0);
    }

    // Restaura la escala original cuando el raton sale
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(1, 1, 1);
    }

    // Maneja el click en la flecha
    public void OnPointerDown(PointerEventData eventData)
    {   
        // Desactiva los colliders de las tareas en la pagina actual
        for (int i = 0; i < TaskManager.Instance.task.Count; i++)
        {
            if (TaskManager.Instance.task[i].Page == pageManager.ActualPage)
            {
                TaskManager.Instance.ObjectTaskList[i].GetComponent<BoxCollider2D>().enabled = false;
            }
        }

        // Actualiza el numero de pagina y el texto
        pageManager.ActualPage ++;
        pageCount.GetComponent<TextMeshProUGUI>().text = $"Página {pageManager.ActualPage + 1} de {pageManager.PageCount}";

        // Activa los colliders de las tareas en la nueva pagina
        for (int i = 0; i < TaskManager.Instance.task.Count; i++)
        {
            if (TaskManager.Instance.task[i].Page == pageManager.ActualPage)
            {
                TaskManager.Instance.ObjectTaskList[i].GetComponent<BoxCollider2D>().enabled = true;
            }
        }
        
        // Inicia la animacion de movimiento de la pagina
        StartCoroutine(LerpPosition(paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position, 
                                  paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position + new Vector3(-400, -400, 0), 
                                  lerpDutarion));

        // Restaura la escala de la flecha
        transform.localScale = initialScale;
    }

    // Corrutina para animar el movimiento de las paginas
    IEnumerator LerpPosition(Vector3 start, Vector3 target, float lerpDutarion)
    {
        // Desactiva temporalmente la interaccion con las flechas
        gameObject.GetComponent<RawImage>().raycastTarget = false;
        arrowPrev.GetComponent<RawImage>().raycastTarget = false;

        float timeElapsed = 0f;

        // Anima el movimiento de la pagina
        while(timeElapsed < lerpDutarion)
        {
            paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position = 
                Vector3.Lerp(start, target, curve.Evaluate(timeElapsed / lerpDutarion));
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Asegura la posicion final
        paperInstantiator.PaperList[pageManager.ActualPage-1].transform.position = target;
        
        // Gestiona la visibilidad de la flecha siguiente segun la pagina
        if (pageManager.ActualPage + 1 != pageManager.PageCount)
        {
            gameObject.GetComponent<RawImage>().raycastTarget = true;
        }
        else
        {
            // Oculta la flecha si es la ultima pagina
            Color color = gameObject.GetComponent<RawImage>().color;
            color.a = 0;
            gameObject.GetComponent<RawImage>().color = color;
        }

        // Reactiva y muestra la flecha anterior
        arrowPrev.GetComponent<RawImage>().raycastTarget = true;        
        Color colorPrev = arrowPrev.GetComponent<RawImage>().color;
        colorPrev.a = 1;
        arrowPrev.GetComponent<RawImage>().color = colorPrev;
    }
}
