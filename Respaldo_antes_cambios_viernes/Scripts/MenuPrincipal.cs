using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public string escenaJuego = "SampleScene";

    void Start()
    {
        // cursor
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Jugar()
    {
        // jugar
        SceneManager.LoadScene(escenaJuego);
    }

    public void Salir()
    {
        // salir
        Application.Quit();
    }
}
