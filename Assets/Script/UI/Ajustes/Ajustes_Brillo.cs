using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



/// <summary>
/// Script que gestiona el brillo general de la aplicación a través de un slider.
/// El valor del brillo se controla mediante el canal Alpha (transparencia) de un panel oscuro superpuesto.
/// Se guarda y recupera automáticamente el valor del brillo utilizando PlayerPrefs.
/// </summary>
public class Ajustes_Brillo : MonoBehaviour
{
    //Declaramos el slider, su valor y la imagen (que en este  caso será un Panel al que le cambiaremos el valor Alpha).
    public Slider slider;
    public float sliderValue; //Valor entre 0 y 1. 
    public Image panelBrillo;


    /// <summary>
    /// Al iniciar, se recupera el valor del brillo almacenado anteriormente (o se pone un valor por defecto si no existe).
    /// Luego, se aplica ese valor como canal alpha al panel de brillo.
    /// </summary>
    void Start()
    {
        //Hacemos que nos dé el valor que pongamos en Unity y, si no tiene valor, que de manera predefinida le ponga 0.2.
        slider.value = PlayerPrefs.GetFloat("brillo", 0.2f);
        //Con esta línea le sacamos el Alpha a nuestro panel(El último valor es el alpha, al que le damos el nombre de sliderValue).
        panelBrillo.color = new Color(panelBrillo.color.r, panelBrillo.color.g, panelBrillo.color.b, sliderValue);

    }
 
    void Update()
    {
        // No se realiza ninguna acción por frame en este script actualmente.
    }

    // <summary>
    /// Este método se llama cuando el usuario mueve el slider.
    /// Actualiza el valor del brillo, lo guarda en PlayerPrefs y lo aplica al panel.
    /// </summary>
    /// <param name="valor">Valor entre 0 y 1 proveniente del Slider.</param>
    public void ChangeSlider(float valor)
    {
        sliderValue = valor;
        PlayerPrefs.SetFloat("brillo", sliderValue); //Cogemos el valor asignido por el slider.
        PlayerPrefs.Save(); //Guardamos inmediatamente el valor en memoria.
        panelBrillo.color = new Color(panelBrillo.color.r, panelBrillo.color.g, panelBrillo.color.b, sliderValue);
    }


}
