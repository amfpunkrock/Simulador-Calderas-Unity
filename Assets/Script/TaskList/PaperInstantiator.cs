using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Este script se encarga de crear y gestionar las paginas de tareas en la interfaz. Instancia las paginas necesarias
// segun la cantidad de tareas, maneja la navegacion entre paginas y actualiza el contador de paginas. Tambien controla
// la visibilidad de la flecha de navegacion siguiente cuando hay mas de una pagina.
public class PaperInstantiator : MonoBehaviour
{
    // Prefab de la pagina a instanciar
    public GameObject paper;
    // Referencia al gestor de paginas
    public PageManager pageManager;
    // Texto que muestra el contador de paginas
    public GameObject paperCount;
    // Flecha para navegar a la siguiente pagina
    public GameObject arrowNext;
    // Array de objetos de tarea
    public GameObject[] objetosTarea;
    // Lista de tareas del sistema
    private List<Task> taskList = new List<Task>();
    // Lista de paginas instanciadas
    private List<GameObject> paperList = new List<GameObject>();

    // Propiedad para acceder a la lista de paginas
    public List<GameObject> PaperList
    {
        get { return paperList; }
    }
    // Numero total de paginas
    private int pageCount;


    void Start()
    {
        // Obtiene la instancia del gestor de tareas
        TaskManager taskListManager = TaskManager.Instance;

        // Obtiene la lista de tareas del gestor
        taskList = taskListManager.task;
        // Inicializa la pagina actual a 0
        pageManager.ActualPage = 0;
        // Calcula el numero total de paginas (4 tareas por pagina)
        pageManager.PageCount = (taskList.Count - 1) / 4 + 1;
        
        // Actualiza el texto del contador de paginas
        paperCount.GetComponent<TextMeshProUGUI>().text = $"Página {pageManager.ActualPage + 1} de {pageManager.PageCount}";
        pageCount = pageManager.PageCount;

        // Activa la flecha siguiente si hay mas de una pagina
        if (pageCount > 1)
        {
            arrowNext.GetComponent<RawImage>().raycastTarget = true;
        }         

        // Crea las paginas necesarias y las agrega a la lista
        for (int i = 0; i < pageCount; i++)
        {
            GameObject newPaper = Instantiate(paper, transform);
            pageManager.ActualPage ++;
            newPaper.transform.SetSiblingIndex(2);
            paperList.Add(newPaper);
        }
        // Reinicia la pagina actual a 0
        pageManager.ActualPage = 0;
    }
}
