using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Multiplayer()
    {
        Debug.Log("Cargando escena multijugador");
        SceneManager.LoadScene("Multijugador");
    }
    public void Exit()
    {
        Debug.Log("Saliendo del juego");
        Application.Quit();
    }
}
