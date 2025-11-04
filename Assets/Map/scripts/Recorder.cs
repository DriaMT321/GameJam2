/*using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class NoteRecorder : MonoBehaviour
{
    public AudioSource song;
    private bool isRecording = false;
    private List<NoteData> recordedNotes = new List<NoteData>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // Empezar/Detener grabación
        {
            if (!isRecording)
            {
                song.Play();
                isRecording = true;
                recordedNotes.Clear();
                Debug.Log("Grabación iniciada.");
            }
            else
            {
                isRecording = false;
                song.Stop();
                SaveNotesToFile();
                Debug.Log("Grabación detenida y guardada.");
            }
        }

        if (isRecording)
        {
            if (Input.GetKeyDown(KeyCode.D)) RecordNote("D");
            if (Input.GetKeyDown(KeyCode.F)) RecordNote("F");
            if (Input.GetKeyDown(KeyCode.J)) RecordNote("J");
            if (Input.GetKeyDown(KeyCode.K)) RecordNote("K");
            if (Input.GetKeyDown(KeyCode.L)) RecordNote("L");
        }
    }

    void RecordNote(string key)
    {
        float time = song.time;
        recordedNotes.Add(new NoteData { key = key, time = time });
        Debug.Log($"Nota {key} grabada en {time} segundos.");
    }

    void SaveNotesToFile()
    {
        string json = JsonUtility.ToJson(new NoteDataList { notes = recordedNotes }, true);
        string path = Path.Combine(Application.dataPath, "notas.json");
        File.WriteAllText(path, json);
        Debug.Log("Notas guardadas en: " + path);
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
*/