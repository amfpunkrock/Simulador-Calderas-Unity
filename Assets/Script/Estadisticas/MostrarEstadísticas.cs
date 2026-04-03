using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/* Script que se encarga de mostrar las estadísticas de los exámenes realizados.
 * El script carga los resultados desde un archivo JSON y los muestra en una interfaz de usuario.
 * Utiliza TextMeshPro para mostrar el texto de los resultados.
 */

public class MostrarEstadísticas : MonoBehaviour
{
    [System.Serializable] // Asegura que la clase sea serializable.
    public class ResultadoExamen // Clase para almacenar el resultado del examen.
    {
        public int intento;
        public int aciertos;
        public int fallos;
        public string fechaHora;
        public float porcentaje;
    }
    [System.Serializable] // Asegura que la clase sea serializable.
    public class HistorialExamenes // Clase para almacenar el historial de exámenes.
    {
        public List<ResultadoExamen> intentos = new List<ResultadoExamen>(); // Lista de resultados de exámenes.
    }
    [SerializeField] private GameObject filaPrefab; // Prefab de la fila que se instanciará para mostrar los resultados.
    [SerializeField] private Transform contenedorFilas; // Contenedor donde se instanciarán las filas.
    private const string NOMBRE_ARCHIVO = "estadisticas_examen.json"; // Nombre del JSON.

    private void Start()
    {
        MostrarResultado(); // Llama al método para cargar y mostrar los resultados al iniciar el script.
    }

    private void MostrarResultado()
    {
        string ruta = Path.Combine(Application.persistentDataPath, NOMBRE_ARCHIVO); // Define la ruta del archivo JSON.
        if (File.Exists(ruta)) // Comprueba si existe el archivo.
        {
            string contenidoJson = File.ReadAllText(ruta); // Lee el contenido del archivo JSON.
            HistorialExamenes historial = JsonUtility.FromJson<HistorialExamenes>(contenidoJson); // Convierte el JSON a un objeto HistorialExamenes.


            foreach (var resultado in historial.intentos) // Itera sobre cada resultado en el historial.
            {
                GameObject nuevaFila = Instantiate(filaPrefab, contenedorFilas); // Crea una nueva fila en el contenedor de contenido.
                TextMeshProUGUI[] textos = nuevaFila.GetComponentsInChildren<TextMeshProUGUI>(); // Obtiene todos los componentes de texto en la nueva fila.

                textos[0].text = resultado.intento.ToString(); // Asigna el número de intento al primer texto.
                textos[1].text = resultado.fechaHora; // Asigna la fecha y hora al cuarto texto.
                textos[2].text = resultado.aciertos.ToString(); // Asigna el número de aciertos al segundo texto.
                textos[3].text = resultado.fallos.ToString(); // Asigna el número de fallos al tercer texto.
                textos[4].text = resultado.porcentaje.ToString("F2") + "%"; // Asigna el porcentaje de aciertos al quinto texto, formateado a dos decimales.
            }
        }
        else // Si el archivo no existe, muestra un mensaje de error.
        {
            Debug.LogError("No se encontró el archivo de resultados.");
        }
    }
}
