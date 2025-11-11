using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using TMPro;

public class NoteSpawner2 : MonoBehaviour
{
    [Header("Configuración del Nivel")]
    public string jsonFileName = "notas"; // Nombre del archivo JSON sin extensión

    [Header("Audio")]
    public AudioSource song;

    [Header("Puntos de spawn por tecla")]
    public Transform spawnA;
    public Transform spawnS;
    public Transform spawnD;
    public Transform spawnF;
    public Transform spawnH;
    public Transform spawnJ;
    public Transform spawnK;
    public Transform spawnL;

    [Header("Prefabs de enemigos por tecla")]
    public GameObject enemyPrefabA;
    public GameObject enemyPrefabS;
    public GameObject enemyPrefabD;
    public GameObject enemyPrefabF;
    public GameObject enemyPrefabH;
    public GameObject enemyPrefabJ;
    public GameObject enemyPrefabK;
    public GameObject enemyPrefabL;

    [Header("Efecto al spawnear")]
    public GameObject spawnEffect;

    [Header("UI")]
    public GameObject endGamePanel;
    public TextMeshProUGUI timerText; // Añadido para UI (Canvas)

    [Header("Texto en el mundo 3D")]
    public TextMeshPro worldTimerText; // Para texto en el mundo 3D

    private List<NoteData2> notes;
    private int nextNoteIndex = 0;
    public float tiempoDeCaida = 2.0f;

    private bool hasFinished = false;
    public float LvlTimer = 166f;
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

        Invoke("EndGameSequence2", LvlTimer);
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
        string displayText = displayValue.ToString();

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
        // Usar el nombre especificado en el inspector
        string fileName = string.IsNullOrEmpty(jsonFileName) ? "notas" : jsonFileName;
        string path = Path.Combine(Application.dataPath, fileName + ".json");

        if (!File.Exists(path))
        {
            Debug.LogError("No se encontró el archivo de notas en: " + path);
            return;
        }

        string json = File.ReadAllText(path);
        NoteDataList2 noteList = JsonUtility.FromJson<NoteDataList2>(json);
        notes = noteList.notes;
        notes.Sort((a, b) => a.time.CompareTo(b.time));

        Debug.Log($"Cargadas {notes.Count} notas desde: {fileName}.json");
    }

    void SpawnEnemy(NoteData2 note)
    {
        Transform spawnPoint = GetSpawnPoint(note.key);
        GameObject enemyPrefab = GetEnemyPrefab(note.key);

        if (spawnPoint == null)
        {
            Debug.LogWarning("No se encontró spawn para tecla: " + note.key);
            return;
        }

        if (enemyPrefab == null)
        {
            Debug.LogWarning("No se encontró prefab para tecla: " + note.key);
            return;
        }

        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        ApplySpawnEffect(spawnPoint.position);
    }

    GameObject GetEnemyPrefab(string key)
    {
        switch (key.ToUpper())
        {
            case "A": return enemyPrefabA;
            case "S": return enemyPrefabS;
            case "D": return enemyPrefabD;
            case "F": return enemyPrefabF;
            case "H": return enemyPrefabH;
            case "J": return enemyPrefabJ;
            case "K": return enemyPrefabK;
            case "L": return enemyPrefabL;
            default: return null;
        }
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
            case "A": return spawnA;
            case "S": return spawnS;
            case "D": return spawnD;
            case "F": return spawnF;
            case "H": return spawnH;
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
        SceneManager.LoadScene("2_Cinema");
    }

    public void LoadSecondCinema()
    {
        SceneManager.LoadScene("3_Cinema");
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

    void EndGameSequence2()
    {
        // Tu lógica para terminar el juego
        if (endGamePanel != null)
        {
            endGamePanel.SetActive(true);
        }
    }
}

// Clases serializables con nombre diferente
[System.Serializable]
public class NoteData2
{
    public string key;
    public float time;
}

[System.Serializable]
public class NoteDataList2
{
    public List<NoteData2> notes;
}