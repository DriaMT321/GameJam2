using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ChangeSceneOnAction : MonoBehaviour
{
    [Header("Escena a cargar")]
    public string sceneName = "NombreDeTuEscena";

    [Header("Acción del Input System")]
    public InputActionReference actionReference;

    private void OnEnable()
    {
        if (actionReference != null)
        {
            actionReference.action.performed += OnActionPerformed;
            actionReference.action.Enable();
        }
        else
        {
            Debug.LogWarning("No se asignó ninguna InputActionReference en " + gameObject.name);
        }
    }

    private void OnDisable()
    {
        if (actionReference != null)
        {
            actionReference.action.performed -= OnActionPerformed;
            actionReference.action.Disable();
        }
    }

    private void OnActionPerformed(InputAction.CallbackContext context)
    {
        Debug.Log($"Acción '{actionReference.action.name}' detectada. Cargando escena: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }
}
