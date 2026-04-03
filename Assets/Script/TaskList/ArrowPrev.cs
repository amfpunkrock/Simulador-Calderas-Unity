// Este script maneja la flecha de navegacion hacia la pagina anterior en una interfaz de lista de tareas.
// Controla la interaccion del usuario con la flecha, la animacion de movimiento de las paginas,
// y la actualizacion de la visibilidad de los elementos de la tarea en cada pagina.
// La flecha se oculta automaticamente en la primera pagina y proporciona retroalimentacion visual
// al usuario mediante efectos de escala cuando el raton pasa sobre ella.

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ArrowPrev : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    // Referencias a otros componentes necesarios
    public PageManager pageManager;
    private Vector3 initialScale;
    public GameObject pageCount;
    public GameObject arrowNext;
    public PaperInstantiator paperInstantiator;
    [SerializeField] private AnimationCurve curve;

    // Variables para la interpolacion de movimiento
    public float lerpDutarion;

    void OnEnable()
    {
        // Establece la escala inicial de la flecha
        initialScale = new Vector3(1, 1, 1);
        transform.localScale = initialScale;

        // Oculta la flecha al inicio ya que empezamos en la primera pagina
        Color color = gameObject.GetComponent<RawImage>().color;
        color.a = 0;
        gameObject.GetComponent<RawImage>().color = color;
    }

    // Aumenta la escala de la flecha cuando el raton pasa sobre ella
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale += new Vector3(0.2f, 0.2f, 0);
    }

    // Restaura la escala original cuando el raton sale de la flecha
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

        // Retrocede una pagina y actualiza el contador
        pageManager.ActualPage --;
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
        StartCoroutine(LerpPosition(paperInstantiator.PaperList[pageManager.ActualPage].transform.position, paperInstantiator.PaperList[pageManager.ActualPage].transform.position + new Vector3(400, 400, 0), lerpDutarion));

        // Restaura la escala de la flecha
        transform.localScale = initialScale;
    }  

    // Corrutina para animar el movimiento de las paginas
    IEnumerator LerpPosition(Vector3 start, Vector3 target, float lerpDutarion)
    {
        // Desactiva temporalmente la interaccion con las flechas durante la animacion
        gameObject.GetComponent<RawImage>().raycastTarget = false;
        arrowNext.GetComponent<RawImage>().raycastTarget = false;

        float timeElapsed = 0f;

        // Realiza la interpolacion del movimiento
        while(timeElapsed < lerpDutarion)
        {
            paperInstantiator.PaperList[pageManager.ActualPage].transform.position = Vector3.Lerp(start, target, curve.Evaluate(timeElapsed / lerpDutarion));
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        paperInstantiator.PaperList[pageManager.ActualPage].transform.position = target;

        // Actualiza la visibilidad de la flecha segun la pagina actual
        if (pageManager.ActualPage + 1 != 1)
        {
            gameObject.GetComponent<RawImage>().raycastTarget = true;
        }
        else
        {
            Color color = gameObject.GetComponent<RawImage>().color;
            color.a = 0;
            gameObject.GetComponent<RawImage>().color = color;
        }

        // Reactiva la flecha siguiente y asegura su visibilidad
        arrowNext.GetComponent<RawImage>().raycastTarget = true;        
        Color colorNext = arrowNext.GetComponent<RawImage>().color;
        colorNext.a = 1;
        arrowNext.GetComponent<RawImage>().color = colorNext;
    }
}
