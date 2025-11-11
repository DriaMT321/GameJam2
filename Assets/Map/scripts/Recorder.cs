/*using System.Collections.Generic;
using UnityEngine;
using System.IO;
using TMPro; // Para el campo de texto opcional

public class NoteRecorder : MonoBehaviour
{
    [Header("Configuración de Grabación")]
    public string jsonFileName = "notas_grabadas"; // Nombre del archivo sin extensión
    public bool appendTimestamp = true; // Agregar fecha para evitar sobreescritura

    [Header("Referencias")]
    public AudioSource song;
    public TMP_InputField fileNameInputField; // Opcional: Input field para nombre

    private bool isRecording = false;
    private List<NoteData> recordedNotes = new List<NoteData>();

    void Start()
    {
        // Si hay un input field, sincronizar con el nombre actual
        if (fileNameInputField != null)
        {
            fileNameInputField.text = jsonFileName;
            fileNameInputField.onEndEdit.AddListener(OnFileNameChanged);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // Empezar/Detener grabación
        {
            if (!isRecording)
            {
                StartRecording();
            }
            else
            {
                StopRecording();
            }
        }

        if (isRecording)
        {
            if (Input.GetKeyDown(KeyCode.A)) RecordNote("A");
            if (Input.GetKeyDown(KeyCode.S)) RecordNote("S");
            if (Input.GetKeyDown(KeyCode.D)) RecordNote("D");
            if (Input.GetKeyDown(KeyCode.F)) RecordNote("F");
            if (Input.GetKeyDown(KeyCode.J)) RecordNote("J");
            if (Input.GetKeyDown(KeyCode.K)) RecordNote("K");
            if (Input.GetKeyDown(KeyCode.L)) RecordNote("L");
            if (Input.GetKeyDown(KeyCode.G)) RecordNote("G");

        }
    }

    void StartRecording()
    {
        song.Play();
        isRecording = true;
        recordedNotes.Clear();
        Debug.Log("Grabación iniciada.");
    }

    void StopRecording()
    {
        isRecording = false;
        song.Stop();
        SaveNotesToFile();
        Debug.Log("Grabación detenida y guardada.");
    }

    void RecordNote(string key)
    {
        float time = song.time;
        recordedNotes.Add(new NoteData { key = key, time = time });
        Debug.Log($"Nota {key} grabada en {time:F2} segundos.");
    }

    void SaveNotesToFile()
    {
        // Generar nombre de archivo final
        string finalFileName = GetFinalFileName();
        string path = Path.Combine(Application.dataPath, finalFileName + ".json");

        // Crear la estructura de datos
        NoteDataList noteList = new NoteDataList { notes = recordedNotes };
        string json = JsonUtility.ToJson(noteList, true);

        // Guardar archivo
        File.WriteAllText(path, json);
        Debug.Log($"Notas guardadas en: {path}");
        Debug.Log($"Total de notas grabadas: {recordedNotes.Count}");
    }

    string GetFinalFileName()
    {
        string baseName = string.IsNullOrEmpty(jsonFileName) ? "notas_grabadas" : jsonFileName;

        if (appendTimestamp)
        {
            string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            return $"{baseName}_{timestamp}";
        }

        return baseName;
    }

    // Método para cambiar el nombre desde UI
    public void OnFileNameChanged(string newName)
    {
        if (!string.IsNullOrEmpty(newName))
        {
            jsonFileName = newName;
            Debug.Log($"Nombre de archivo cambiado a: {jsonFileName}");
        }
    }

    // Métodos públicos para control externo
    public void SetFileName(string fileName)
    {
        jsonFileName = fileName;
        if (fileNameInputField != null)
            fileNameInputField.text = fileName;
    }

    public void SetAppendTimestamp(bool append)
    {
        appendTimestamp = append;
    }

    public void StartRecordingManual()
    {
        if (!isRecording)
            StartRecording();
    }

    public void StopRecordingManual()
    {
        if (isRecording)
            StopRecording();
    }

    public bool IsRecording()
    {
        return isRecording;
    }

    public int GetRecordedNotesCount()
    {
        return recordedNotes.Count;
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
}*/