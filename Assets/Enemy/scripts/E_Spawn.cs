using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using TMPro;

public class NoteSpawner : MonoBehaviour
{
    [Header("Configuración del Nivel")]
    public string jsonFileName = "notas"; // Nombre del archivo JSON sin extensión

    [Header("Audio")]
    public AudioSource song;

    [Header("Puntos de spawn por tecla")]
    public Transform spawnD;
    public Transform spawnF;
    public Transform spawnJ;
    public Transform spawnK;
    public Transform spawnL;

    [Header("Prefab del enemigo")]
    public GameObject enemyPrefab;

    [Header("Efecto al spawnear")]
    public GameObject spawnEffect;

    [Header("UI")]
    public GameObject endGamePanel;
    public TextMeshProUGUI timerText; // Para UI (Canvas)

    [Header("Texto en el mundo 3D")]
    public TextMeshPro worldTimerText; // Para texto en el mundo 3D

    private List<NoteData> notes;
    private int nextNoteIndex = 0;
    public float tiempoDeCaida = 2.0f;

    private bool hasFinished = false;
    public float LvlTimer = 154f;
    public TextMeshPro LvlDuration;

    // Variables para el temporizador
    private float gameStartTime;
    private float timerDuration = 150f;
    private bool timerActive = true;

    void Start()
    {
        LoadNotes();

        if (song != null)
            song.Play();

        if (endGamePanel != null)
            endGamePanel.SetActive(false);

        // Inicializar temporizador
        gameStartTime = Time.time;
        UpdateTimerDisplay(0);

        Invoke("EndGameSequence", LvlTimer);
    }

    void Update()
    {
        if (song == null || notes == null || nextNoteIndex >= notes.Count) return;

        float currentTime = song.time + tiempoDeCaida;

        while (nextNoteIndex < notes.Count && currentTime >= notes[nextNoteIndex].time)
        {
            SpawnEnemy(notes[nextNoteIndex]);
            nextNoteIndex++;
        }

        // Actualizar temporizador
        if (timerActive)
        {
            UpdateTimer();
        }

        if (!song.isPlaying && song.time > 0f)
        {
            hasFinished = true;
        }
    }

    void UpdateTimer()
    {
        float elapsedTime = Time.time - gameStartTime;
        float progress = Mathf.Clamp01(elapsedTime / timerDuration);
        float timerValue = progress * 100f;

        UpdateTimerDisplay(timerValue);

        if (timerValue >= 100f)
        {
            timerActive = false;
            UpdateTimerDisplay(100f);
        }
    }

    void UpdateTimerDisplay(float value)
    {
        int displayValue = Mathf.RoundToInt(value);
        string displayText = displayValue.ToString() + "%";

        // Actualizar texto UI (Canvas)
        if (timerText != null)
        {
            timerText.text = displayText;
        }

        // Actualizar texto en el mundo 3D
        if (worldTimerText != null)
        {
            worldTimerText.text = displayText;
        }

        // Debug para verificar
        if (displayValue % 10 == 0) // Mostrar cada 10 unidades para no saturar
        {
            //Debug.Log($"Temporizador: {displayValue} - UI: {timerText != null} - World: {worldTimerText != null}");
        }
    }

    void LoadNotes()
    {
        if (string.IsNullOrEmpty(jsonFileName))
            jsonFileName = "notas";

        TextAsset jsonFile = Resources.Load<TextAsset>(jsonFileName);
        if (jsonFile == null)
        {
            Debug.LogError("No se encontró el archivo JSON en Resources: " + jsonFileName);
            return;
        }

        NoteDataList noteList = JsonUtility.FromJson<NoteDataList>(jsonFile.text);
        notes = noteList.notes;
        notes.Sort((a, b) => a.time.CompareTo(b.time));

        Debug.Log($"Cargadas {notes.Count} notas desde Resources/{jsonFileName}.json");
    }


    void SpawnEnemy(NoteData note)
    {
        Transform spawnPoint = GetSpawnPoint(note.key);
        if (spawnPoint == null)
        {
            Debug.LogWarning("No se encontró spawn para tecla: " + note.key);
            return;
        }

        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        ApplySpawnEffect(spawnPoint.position);
    }

    void ApplySpawnEffect(Vector3 spawnPosition)
    {
        if (spawnEffect != null)
        {
            GameObject effect = Instantiate(spawnEffect, spawnPosition, Quaternion.identity);
            Destroy(effect, 2f);
        }
    }

    Transform GetSpawnPoint(string key)
    {
        switch (key.ToUpper())
        {
            case "D": return spawnD;
            case "F": return spawnF;
            case "J": return spawnJ;
            case "K": return spawnK;
            case "L": return spawnL;
            default: return null;
        }
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadFirstCinema()
    {
        SceneManager.LoadScene("1_Cinema");
    }

    public void LoadSecondCinema()
    {
        SceneManager.LoadScene("2_Cinema");
    }

    // Métodos públicos para controlar el temporizador
    public void StartTimer()
    {
        timerActive = true;
        gameStartTime = Time.time;
    }

    public void StopTimer()
    {
        timerActive = false;
    }

    public void ResetTimer()
    {
        gameStartTime = Time.time;
        UpdateTimerDisplay(0);
        timerActive = true;
    }

    public float GetCurrentTimerValue()
    {
        float elapsedTime = Time.time - gameStartTime;
        float progress = Mathf.Clamp01(elapsedTime / timerDuration);
        return progress * 100f;
    }

    // Método para cambiar el archivo JSON en tiempo de ejecución
    public void SetJsonFile(string newFileName)
    {
        jsonFileName = newFileName;
        ReloadNotes();
    }

    // Método para recargar las notas con el archivo actual
    public void ReloadNotes()
    {
        nextNoteIndex = 0;
        LoadNotes();
    }
}

[System.Serializable]
public class NoteData
{
    public string key;
    public float time;
}

[System.Serializable]
public class NoteDataList
{
    public List<NoteData> notes;
}