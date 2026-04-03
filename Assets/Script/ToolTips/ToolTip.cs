using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Script que gestiona un tooltip interactivo para mostrar información de un objeto en pantalla.
public class ToolTip : MonoBehaviour
{
    // Material que se usará para resaltar el objeto al pasar el mouse.
    public Material colorResaltado;

    // Almacena el color original del material.
    private Color colorOriginal;

    // Referencias a los textos UI que se actualizarán.
    private TMP_Text TextoNombre, TextoTag, TextoDescripcion;

    // Bandera para saber si el objeto está en primer plano (modo destacado).
    private bool enPrimerPlano = false;

    // Referencias a componentes de renderizado y materiales.
    public MeshRenderer meshRenderer;
    public Material material;       // Material normal del objeto.
    public Material transparente;   // Material transparente que se aplica al activar modo "primer plano".

    // Control para evitar que el evento `OnMouseExit` se dispare justo después de ocultar el tooltip.
    private bool ignorarMouseExit = false;

    // Referencia estática al objeto que actualmente está en primer plano.
    public static ToolTip objetoEnPrimerPlano;

    // Texto personalizado de descripción del objeto, editable desde el inspector.
    [TextArea(2, 5)]
    public string descripcionObjeto;

    // Inicialización del objeto.
    void Start()
    {
        // Aplica el material normal.
        GetComponent<Renderer>().material = material;

        // Almacena el color original del material si está disponible.
        if (GetComponent<Renderer>() != null)
        {
            colorOriginal = GetComponent<Renderer>().material.color;
        }

        // Encuentra los elementos UI por nombre en la escena y los asocia.
        TextoNombre = GameObject.Find("Nombre")?.GetComponent<TMP_Text>();
        TextoTag = GameObject.Find("Tag")?.GetComponent<TMP_Text>();
        TextoDescripcion = GameObject.Find("Descripción")?.GetComponent<TMP_Text>();

        // Limpia los textos al iniciar.
        if (TextoNombre != null)
            TextoNombre.text = " ";

        if (TextoTag != null)
            TextoTag.text = "";

        if (TextoDescripcion != null)
            TextoDescripcion.text = "";
    }

    // Se ejecuta en cada frame.
    private void Update()
    {
        // Si se presiona la tecla "J", vuelve a habilitar el collider y el material normal.
        if (Input.GetKeyDown(KeyCode.J))
        {
            MeshCollider mesh = GetComponent<MeshCollider>();
            if (mesh != null) mesh.enabled = true;

            GetComponent<Renderer>().material = material;
        }
    }

    // Se ejecuta mientras el mouse está sobre el objeto.
    void OnMouseOver()
    {
        // Si se presiona la tecla "O", activa el modo primer plano (transparente y sin colisión).
        if (Input.GetKeyDown(KeyCode.O))
        {
            // Evita que más de un objeto esté en primer plano al mismo tiempo.
            if (objetoEnPrimerPlano != null && objetoEnPrimerPlano != this)
                return;

            if (!enPrimerPlano)
            {
                ignorarMouseExit = true;

                // Aplica el material transparente y desactiva el collider.
                GetComponent<Renderer>().material = transparente;
                MeshCollider mesh = GetComponent<MeshCollider>();
                if (mesh != null) mesh.enabled = false;

                return; // IMPORTANTE: evita aplicar el color de resaltado en el mismo frame.
            }
        }

        // Si se presiona la tecla "P", restaura el material normal.
        if (Input.GetKeyDown(KeyCode.P))
        {
            GetComponent<Renderer>().material = material;
        }

        // Solo resaltar si el material actual no es el transparente.
        if (GetComponent<Renderer>().sharedMaterial != transparente)
        {
            GetComponent<Renderer>().material = colorResaltado;
        }

        // Si hay otro objeto en primer plano, no mostrar info extra.
        if (!enPrimerPlano && ObjetoInteractivo.ObtenerObjetoEnPrimerPlano() != null)
        {
            return;
        }

        // Mostrar información del objeto en el tooltip.
        if (!enPrimerPlano)
        {
            if (TextoNombre != null)
                TextoNombre.text = "\n" + gameObject.name;

            if (TextoTag != null)
                TextoTag.text = "Tag:  " + gameObject.tag;

            if (TextoDescripcion != null)
                TextoDescripcion.text = "Descripción:\n\n" + descripcionObjeto;
        }

        // Si está en primer plano, muestra el material normal.
        if (enPrimerPlano)
        {
            GetComponent<Renderer>().material = material;
        }
    }

    // Se ejecuta cuando el mouse deja de estar sobre el objeto.
    void OnMouseExit()
    {
        if (ignorarMouseExit)
        {
            ignorarMouseExit = false; // Solo se ignora una vez.
            return;
        }

        // Si el material actual no es el transparente, restaurar el normal.
        if (GetComponent<Renderer>().material != transparente)
        {
            GetComponent<Renderer>().material = material;
        }

        // Si hay otro objeto en primer plano, no borrar el texto.
        if (!enPrimerPlano && ObjetoInteractivo.ObtenerObjetoEnPrimerPlano() != null)
        {
            return;
        }

        // Limpia los textos del tooltip si no está en primer plano.
        if (!enPrimerPlano)
        {
            if (TextoNombre != null)
                TextoNombre.text = "";

            if (TextoTag != null)
                TextoTag.text = "";

            if (TextoDescripcion != null)
                TextoDescripcion.text = "";
        }
    }

    // Método público para poner este objeto en primer plano.
    public void MostrarTooltipEnPrimerPlano()
    {
        enPrimerPlano = true;
        objetoEnPrimerPlano = this;
        OnMouseOver(); // Fuerza la actualización del tooltip.
    }

    // Método público para quitar este objeto del primer plano.
    public void OcultarTooltipEnPrimerPlano()
    {
        enPrimerPlano = false;
        if (objetoEnPrimerPlano == this)
            objetoEnPrimerPlano = null;

        OnMouseExit(); // Fuerza ocultar tooltip.
    }
}



//Este script gestiona la visualización de un tooltip informativo para objetos en Unity.
//Cuando el cursor pasa sobre un objeto, se muestra información como el nombre, tag y una descripción.

//Además:

//Cambia el material del objeto para resaltarlo visualmente.

//Permite poner un objeto en modo "primer plano" con la tecla O, lo que lo hace transparente y desactiva su colisión.

//Con la tecla J se puede restaurar su estado normal.

//Soporta el resaltado con un material especial (colorResaltado) y el control del texto a través de componentes TextMeshPro.