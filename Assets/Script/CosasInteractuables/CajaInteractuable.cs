using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaInteractuable : MonoBehaviour, IInteract
{

    public string Texto;
    public void Interact()
    {
        Debug.Log(Texto);
    }
        
}
