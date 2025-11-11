using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenUI : MonoBehaviour
{
    // Reinicia la escena actual
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Carga la escena del menú principal (ajusta el nombre según corresponda)
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
