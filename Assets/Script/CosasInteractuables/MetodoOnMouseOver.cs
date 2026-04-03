using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MetodoOnMouseOver : MonoBehaviour
{
    public Color Color;
    
    private void OnMouseEnter()
    {
        gameObject.GetComponent<Renderer>().material.color = Color;
        Debug.Log("Mouse is over GameObject.");

        

    }

    void OnMouseExit()
    {
        gameObject.GetComponent<Renderer>().material.color = Color.white;
    }

  
    

    
    
}

