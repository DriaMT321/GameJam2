using UnityEngine;
using System;
using System.Collections;

public class AudioMetronome : MonoBehaviour
{
    [Header("Configuración Musical")]
    public AudioSource song;
    public float beatsPerMinute = 120f;

    public event Action<int> OnQuarterNote; // Se dispara en cada negra (1/4)
    public event Action<int, int> OnQuarterNoteChange;

    private float quarterNoteDuration;
    private int currentQuarterNote = 0;
    private int previousQuarterNote = -1;

    public int CurrentQuarterNote => currentQuarterNote;
    public float QuarterNoteDuration => quarterNoteDuration;
    public bool IsPlaying => song != null && song.isPlaying;
    public float CurrentBPM => beatsPerMinute;

    void Start()
    {
        quarterNoteDuration = 60f / beatsPerMinute;
        Debug.Log($"Metrónomo configurado: {beatsPerMinute} BPM - Base en negras (1/4)");
    }

    void Update()
    {
        if (song == null || !song.isPlaying) return;

        int newQuarterNote = Mathf.FloorToInt(song.time / quarterNoteDuration);

        if (newQuarterNote != currentQuarterNote)
        {
            previousQuarterNote = currentQuarterNote;
            currentQuarterNote = newQuarterNote;

            OnQuarterNoteChange?.Invoke(previousQuarterNote, currentQuarterNote);
            OnQuarterNote?.Invoke(currentQuarterNote);
        }
    }

    // Métodos de utilidad para conversión
    public int GetMeasureFromQuarterNote(int quarterNote)
    {
        return (quarterNote / 4) + 1;
    }

    public int GetBeatInMeasure(int quarterNote)
    {
        return quarterNote % 4;
    }

    public float GetSongTime()
    {
        return song != null ? song.time : 0f;
    }

    public float GetProgressToNextQuarterNote()
    {
        if (song == null) return 0f;

        float currentQNTime = currentQuarterNote * quarterNoteDuration;
        float nextQNTime = (currentQuarterNote + 1) * quarterNoteDuration;
        float progress = (song.time - currentQNTime) / (nextQNTime - currentQNTime);

        return Mathf.Clamp01(progress);
    }

    public void ResetMetronome()
    {
        currentQuarterNote = 0;
        previousQuarterNote = -1;
    }

    // Método para debug
    public string GetCurrentTempoInfo()
    {
        return $"{beatsPerMinute} BPM - Negra {currentQuarterNote}";
    }

    // Para compatibilidad con scripts existentes
    public int GetCurrentMeasure()
    {
        return GetMeasureFromQuarterNote(currentQuarterNote);
    }

    public int GetBeatInMeasure()
    {
        return GetBeatInMeasure(currentQuarterNote);
    }
}