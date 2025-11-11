using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Events;
using System.Collections.Generic;

public class DialogueSystem : MonoBehaviour
{
    [System.Serializable]
    public class DialogueLine
    {
        public AudioClip audioClip;
        [TextArea(3, 5)]
        public string subtitleText;
    }

    [Header("Configuración de Diálogo")]
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();

    [Header("Referencias UI")]
    public TextMeshPro subtitleText;
    public GameObject dialoguePanel;

    [Header("Input Actions")]
    public InputActionReference nextDialogueAction;

    [Header("Configuración")]
    public float endDelay = 2f;
    public bool startOnStart = true; // Nueva variable para iniciar automáticamente

    // EVENTOS PÚBLICOS
    public UnityEvent<int> OnDialogueStarted; // Notifica el número de diálogo que empezó
    public UnityEvent<int> OnDialogueEnded;   // Notifica el número de diálogo que terminó

    private AudioSource audioSource;
    private int currentLineIndex = -1;
    private bool isDialogueActive = false;
    private bool canAdvance = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        nextDialogueAction.action.Enable();
        nextDialogueAction.action.performed += OnNextDialogue;

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (subtitleText != null) subtitleText.text = "";

        // Iniciar diálogo automáticamente al empezar
        if (startOnStart && dialogueLines.Count > 0)
        {
            StartDialogue();
        }
    }

    void OnNextDialogue(InputAction.CallbackContext context)
    {
        if (isDialogueActive && canAdvance)
        {
            AdvanceDialogue();
        }
    }

    public void StartDialogue()
    {
        if (dialogueLines.Count == 0) return;

        isDialogueActive = true;
        currentLineIndex = -1;

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        AdvanceDialogue();
    }

    void AdvanceDialogue()
    {
        // Notificar fin del diálogo anterior
        if (currentLineIndex >= 0)
        {
            OnDialogueEnded?.Invoke(currentLineIndex + 1); // +1 porque los diálogos empiezan en 1
        }

        currentLineIndex++;

        if (currentLineIndex >= dialogueLines.Count)
        {
            EndDialogue();
            return;
        }

        PlayCurrentLine();
    }

    void PlayCurrentLine()
    {
        DialogueLine currentLine = dialogueLines[currentLineIndex];

        // NOTIFICAR INICIO DEL DIÁLOGO ACTUAL
        OnDialogueStarted?.Invoke(currentLineIndex + 1); // +1 para que sea 1-based

        if (subtitleText != null)
        {
            subtitleText.text = currentLine.subtitleText;
        }

        if (currentLine.audioClip != null)
        {
            audioSource.clip = currentLine.audioClip;
            audioSource.Play();

            canAdvance = false;
            Invoke("EnableAdvance", currentLine.audioClip.length);
        }
        else
        {
            canAdvance = true;
        }

        Debug.Log($"🗣️ Diálogo {currentLineIndex + 1} iniciado");
    }

    void EnableAdvance()
    {
        canAdvance = true;
    }

    void EndDialogue()
    {
        isDialogueActive = false;
        canAdvance = false;

        if (subtitleText != null) subtitleText.text = "";
        if (dialoguePanel != null)
        {
            Invoke("HideDialoguePanel", endDelay);
        }

        Debug.Log("✅ Diálogo terminado");
    }

    void HideDialoguePanel()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void StopDialogue()
    {
        if (audioSource.isPlaying) audioSource.Stop();
        EndDialogue();
    }

    void OnDestroy()
    {
        nextDialogueAction.action.performed -= OnNextDialogue;
    }
}