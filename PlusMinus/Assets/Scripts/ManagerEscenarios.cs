using UnityEngine;
using UnityEngine.SceneManagement; // 1. ¡Importante! Necesitas esto para manejar escenas

public class ManagerEscenarios : MonoBehaviour
{
    // Esta es la función pública que llamarás desde el botón.
    // "nombreDeLaEscena" es el texto que le pasaremos desde el Inspector del botón.
    public void CambiarEscena(string nombreDeLaEscena)
    {
        // Carga la escena que tenga el nombre que le pasamos
        SceneManager.LoadScene(nombreDeLaEscena);
    }

    // --- Funciones Adicionales (Opcional) ---

    // Función específica para reiniciar la escena actual
    public void ReiniciarEscena()
    {
        // Obtiene el nombre de la escena que está activa ahora y la vuelve a cargar
        string escenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(escenaActual);
    }

    // Función específica para salir del juego
    public void SalirDelJuego()
    {
        Debug.Log("SALIENDO DEL JUEGO..."); // Mensaje para probar en el editor
        Application.Quit();
    }
}