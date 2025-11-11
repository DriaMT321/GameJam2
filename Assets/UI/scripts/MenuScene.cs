using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScene : MonoBehaviour
{

    // Carga la escena del menú principal (ajusta el nombre según corresponda)
    public void Play()
    {
        SceneManager.LoadScene("LP");
    }
}
