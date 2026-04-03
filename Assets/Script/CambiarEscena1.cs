using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena1 : MonoBehaviour
{
    public void CambiarEscena(string LoginScene)
    {
        SceneManager.LoadScene(LoginScene);

    }
}


