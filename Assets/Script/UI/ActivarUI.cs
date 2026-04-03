using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIOnOff : MonoBehaviour
{   
    [SerializeField] private Canvas uiObject;

    // Start is called before the first frame update
    void Start()
    {
        uiObject = GetComponent<Canvas>();
        uiObject.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
           uiObject.enabled = !uiObject.enabled;
        }
        
        
    }

}
