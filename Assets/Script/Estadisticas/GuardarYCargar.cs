using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static MostrarEstadísticas;

/* Script que se encarga de guardar y cargar los resultados de un examen en un archivo JSON.
 * El script utiliza la clase JsonUtility para serializar y deserializar los datos.
 * Se guarda el número de intentos, aciertos, fallos, fecha y hora del examen, y el porcentaje de aciertos.
 * El archivo se guarda en la ruta Application.persistentDataPath con el nombre "estadisticas_examen.json".
 */

public class GuardarYCargar : MonoBehaviour
{
    [System.Serializable] // Asegura que la clase sea serializable.
    public class ResultadoExamane // Clase para almacenar el resultado del examen.
    {
        public int intento;
        public int aciertos;
        public int fallos;
        public string fechaHora; // Almacena la fecha y hora del examen.
        public float porcentaje;
    }
    [System.Serializable] // Asegura que la clase sea serializable.
    public class HistorialExamenes // Clase para almacenar el historial de exámenes.
    {
        public List<ResultadoExamen> intentos = new List<ResultadoExamen>(); // Lista de resultados de exámenes.
    }
    private const string NOMBRE_ARCHIVO = "estadisticas_examen.json"; // Nombre del archivo donde se guardarán los resultados.

    public void GuardarResultado(int aciertos, int fallos) // Método para guardar los resultados en un archivo JSON.
    {
        string ruta = Path.Combine(Application.persistentDataPath, NOMBRE_ARCHIVO); // Define la ruta del archivo.
        HistorialExamenes historial; // Crea una nueva instancia de HistorialExamenes.
        if (File.Exists(ruta)) // Verifica si el archivo ya existe.
        {
            string contenidoJson = File.ReadAllText(ruta); // Lee el contenido del archivo.
            historial = JsonUtility.FromJson<HistorialExamenes>(contenidoJson); // Convierte el JSON a un objeto HistorialExamenes.
        }
        else // Si el archivo no existe, crea una nueva instancia de HistorialExamenes.
        {
            historial = new HistorialExamenes();
        }

        ResultadoExamen nuevoResultado = new ResultadoExamen(); // Crear una nueva instancia de ResultadoExamane.
        nuevoResultado.intento = historial.intentos.Count + 1; // Asigna el número de intento.
        nuevoResultado.aciertos = aciertos; // Asigna el número de aciertos.
        nuevoResultado.fallos = fallos; // Asigna el número de fallos.
        nuevoResultado.fechaHora = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // Asigna la fecha y hora actual.
        historial.intentos.Add(nuevoResultado); // Agrega el nuevo resultado al historial.
        nuevoResultado.porcentaje = (aciertos + fallos) > 0 ? (float)aciertos / (aciertos + fallos) * 100f : 0f; // Calcula el porcentaje de aciertos.

        string jsonFinal = JsonUtility.ToJson(historial, true); // Convierte el objeto a JSON, el true hace que el JSON sea legible.
        File.WriteAllText(ruta, jsonFinal); // Escribe el JSON en el archivo.
        Debug.Log("Resultado guardado en: " + ruta); // Muestra la ruta del archivo guardado.
    }
    public void CargarResultado(int intento) // Método para cargar los resultados desde un archivo JSON.
    {
        string ruta = Path.Combine(Application.persistentDataPath, NOMBRE_ARCHIVO); // Define la ruta del archivo.
        if (File.Exists(ruta)) // Verifica si el archivo existe.
        {
            string contenidoJson = File.ReadAllText(ruta); // Lee el contenido del archivo.
            HistorialExamenes historial = JsonUtility.FromJson<HistorialExamenes>(contenidoJson); // Convierte el JSON a un objeto ResultadoExamane.
        }
        else // Si el archivo no existe, muestra un mensaje de error.
        {
            Debug.LogError("No se encontró el archivo de resultados.");
        }
    }
}
