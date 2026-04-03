using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Ajustes_Calidad : MonoBehaviour
{
    // Start is called before the first frame update
    public TMP_Dropdown dropdown;
    public int calidad;

    void Start()
    {
        calidad = PlayerPrefs.GetInt("numeroCalidad", 3);
        dropdown.value = calidad;
        AjustarCalidad();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AjustarCalidad()
    {

        QualitySettings.SetQualityLevel(dropdown.value);
        PlayerPrefs.SetInt("numeroCalidad", dropdown.value);
        calidad = dropdown.value;
        PlayerPrefs.Save();

    }

}
