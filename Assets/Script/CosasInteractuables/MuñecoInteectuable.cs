using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MuñecoInteectuable : MonoBehaviour
{
    private void Update()
    {if (Input.GetKeyDown(KeyCode.E))
        {
            Destroy(gameObject);
        }
    }
       public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Sphere")
        {
            Destroy(gameObject);
        }
    }

    
    


}
