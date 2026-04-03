using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscena : MonoBehaviour
{
    //Crear una variable para el tiempo de espera
    public int delayMilliseconds = 1000;

    public void LoadScene(string sceneName)
    {
        // Cargar la escena despu�s de un retraso
        Thread.Sleep(delayMilliseconds);
        SceneManager.LoadScene(sceneName);
    }
}