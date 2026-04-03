using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscenaInteraccion : MonoBehaviour
{
    public int numeroEscena;
    public GameObject texto;

    private bool playerDentro;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L) && playerDentro == true)
        {
            SceneManager.LoadScene(numeroEscena);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            texto.SetActive(true);
            playerDentro = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            texto.SetActive(false);
            playerDentro = false;
        }
    }
}
