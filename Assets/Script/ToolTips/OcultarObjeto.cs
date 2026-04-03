using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class OcultarObjeto : MonoBehaviour
{
    public Renderer targetRenderer;
    public int materialIndex = 0;
    private Material mat;

    private void Start()
    {

        // Verificamos que el renderer esté asignado y que el índice de material sea válido.

        if (targetRenderer != null && targetRenderer.materials.Length > materialIndex)
        {
            // Asignamos el material deseado a la variable 'mat'.
            mat = targetRenderer.materials[materialIndex];
            Debug.Log("Material asignado correctamente: " + mat.name);
        }
        else
        {
            // Si no se encuentra el material, lanzamos una advertencia.
            Debug.LogWarning("No se encontró el material en el índice indicado.");
        }
    }

    // Solo ejecuta mientras el cursor esté encima del objeto con este script.
    void OnMouseOver()
    {
        if (Input.GetKeyDown(KeyCode.O))   // Si se presiona la tecla 'O', activamos el modo transparente.
        {
            Debug.Log("Tecla O pulsada");
            SetMaterialToTransparent();
        }

        if (Input.GetKeyDown(KeyCode.P))   // Si se presiona la tecla 'P', activamos el modo opaco.
        {
            Debug.Log("Tecla P pulsada");
            SetMaterialToOpaque();
        }
    }


    // Método para hacer el material transparente.
    private void SetMaterialToTransparent()
    {

        // Verificamos que el material esté asignado.
        if (mat == null)
        {
            Debug.LogWarning("Material no asignado");
            return;
        }

        // Cambiamos propiedades del material para que se vea como transparente:
        mat.SetFloat("_Surface", 1); // Transparent
        mat.SetFloat("_Blend", 0);   // Alpha
        mat.SetFloat("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = (int)RenderQueue.Transparent;

        Debug.Log("Cambiado a TRANSPARENT");
    }


    // Método para hacer el material opaco nuevamente.
    private void SetMaterialToOpaque()
    {

        
        if (mat == null)
        {
            Debug.LogWarning("Material no asignado");
            return;
        }

        // Restauramos las propiedades para que el material sea opaco:
        mat.SetFloat("_Surface", 0); // Opaque
        mat.SetFloat("_Blend", 0);
        mat.SetFloat("_ZWrite", 1);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.DisableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = (int)RenderQueue.Geometry;

        Debug.Log("Cambiado a OPAQUE");
    }
}
