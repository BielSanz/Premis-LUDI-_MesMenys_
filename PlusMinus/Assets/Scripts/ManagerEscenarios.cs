using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerEscenarios : MonoBehaviour
{

    public void CambiarEscena(string nombreDeLaEscena)
    {

        SceneManager.LoadScene(nombreDeLaEscena);
    }


    public void ReiniciarEscena()
    {
      
        string escenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(escenaActual);
    }

   
    public void SalirDelJuego()
    {
        Debug.Log("SALIENDO DEL JUEGO...");
        Application.Quit();
    }
}