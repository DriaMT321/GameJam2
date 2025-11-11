using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueEventManager : MonoBehaviour
{
    [Header("Referencia al DialogueSystem")]
    public DialogueSystem dialogueSystem;

    [Header("Prefabs para Spawn")]
    public GameObject prefabForDialogue4;
    public Transform spawnPointForDialogue4; // Opcional: posición específica

    public GameObject prefabForDialogue6;
    public Transform spawnPointForDialogue6; // Opcional: posición específica

    [Header("Configuración de Escena")]
    public string sceneToLoadAfterDialogue8 = "MainMenu";

    void Start()
    {
        // Conectar eventos si no está asignado en el Inspector
        if (dialogueSystem == null)
        {
            dialogueSystem = FindAnyObjectByType<DialogueSystem>();
        }

        if (dialogueSystem != null)
        {
            dialogueSystem.OnDialogueStarted.AddListener(OnDialogueStarted);
            dialogueSystem.OnDialogueEnded.AddListener(OnDialogueEnded);
        }
        else
        {
            Debug.LogError("❌ No se encontró DialogueSystem");
        }
    }

    void OnDialogueStarted(int dialogueNumber)
    {
        Debug.Log($"🎯 Diálogo {dialogueNumber} iniciado - Verificando eventos...");

        switch (dialogueNumber)
        {
            case 4:
                SpawnPrefabForDialogue4();
                break;
            case 6:
                SpawnPrefabForDialogue6();
                break;
            case 8:
                // Preparar cambio de escena (se ejecutará cuando termine el diálogo 8)
                Debug.Log("🎮 Preparando cambio de escena después del diálogo 8");
                break;
        }
    }

    void OnDialogueEnded(int dialogueNumber)
    {
        Debug.Log($"🎯 Diálogo {dialogueNumber} terminado");

        if (dialogueNumber == 8)
        {
            LoadSceneAfterDialogue8();
        }
    }

    void SpawnPrefabForDialogue4()
    {
        if (prefabForDialogue4 != null)
        {
            Vector3 spawnPosition = spawnPointForDialogue4 != null ?
                spawnPointForDialogue4.position : GetDefaultSpawnPosition();

            Instantiate(prefabForDialogue4, spawnPosition, Quaternion.identity);
            Debug.Log($"🎁 Prefab 4 instanciado: {prefabForDialogue4.name}");
        }
        else
        {
            Debug.LogWarning("⚠️ Prefab para diálogo 4 no asignado");
        }
    }

    void SpawnPrefabForDialogue6()
    {
        if (prefabForDialogue6 != null)
        {
            Vector3 spawnPosition = spawnPointForDialogue6 != null ?
                spawnPointForDialogue6.position : GetDefaultSpawnPosition();

            Instantiate(prefabForDialogue6, spawnPosition, Quaternion.identity);
            Debug.Log($"🎁 Prefab 6 instanciado: {prefabForDialogue6.name}");
        }
        else
        {
            Debug.LogWarning("⚠️ Prefab para diálogo 6 no asignado");
        }
    }

    void LoadSceneAfterDialogue8()
    {
        if (!string.IsNullOrEmpty(sceneToLoadAfterDialogue8))
        {
            Debug.Log($"🎮 Cambiando a escena: {sceneToLoadAfterDialogue8}");
            SceneManager.LoadScene(sceneToLoadAfterDialogue8);
        }
        else
        {
            Debug.LogWarning("⚠️ No hay escena configurada para cargar después del diálogo 8");
        }
    }

    Vector3 GetDefaultSpawnPosition()
    {
        // Posición por defecto (frente a la cámara)
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            return mainCamera.transform.position + mainCamera.transform.forward * 2f;
        }
        return transform.position + Vector3.forward * 2f;
    }

    void OnDestroy()
    {
        // Limpiar eventos
        if (dialogueSystem != null)
        {
            dialogueSystem.OnDialogueStarted.RemoveListener(OnDialogueStarted);
            dialogueSystem.OnDialogueEnded.RemoveListener(OnDialogueEnded);
        }
    }
}