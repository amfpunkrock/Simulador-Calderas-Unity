// Este script gestiona la paginacion de las tareas en la interfaz.
// Calcula el numero total de paginas basado en la cantidad de tareas disponibles,
// mostrando 4 tareas por pagina. Mantiene un seguimiento de la pagina actual
// y proporciona acceso a esta informacion a traves de propiedades.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PageManager : MonoBehaviour
{
    // Numero total de paginas disponibles
    private int pageCount;
    public int PageCount 
    {
        get { return pageCount; }
        set { pageCount = value; }
    }

    // Pagina actual que se esta mostrando
    private int actualPage;
    public int ActualPage 
    {
        get { return actualPage; }
        set { actualPage = value; }
    }

    void Start()
    {
        // Calcula el numero total de paginas dividiendo el total de tareas entre 4
        // y redondeando hacia arriba para asegurar que todas las tareas sean visibles
        TaskManager taskManager = TaskManager.Instance;
        pageCount = (taskManager.task.Count - 1) / 4 + 1;
    }
}
