/*using UnityEngine;
using System.Collections;
using System;

public class Metronome : MonoBehaviour
{
    [Header("Configuración del Metrónomo")]
    public float bpm = 120f; // Pulsos por minuto
    public TimeSignature timeSignature = TimeSignature.FourFour;
    public int beatsPerMeasure = 4; // Para time signatures personalizados

    [Header("Estado")]
    public bool isPlaying = false;
    public bool startOnAwake = true;

    [Header("Debug")]
    public bool showDebug = true;

    // Eventos del metrónomo
    public event Action<int> OnBeat; // Pasa el número de beat (1, 2, 3, 4)
    public event Action<int> OnMeasure; // Pasa el número de medida
    public event Action<int> OnSubBeat; // Para subdivisiones (medios beats, etc.)

    // Variables internas
    private float beatInterval; // Tiempo entre beats en segundos
    private float subBeatInterval; // Tiempo entre subdivisiones
    private int currentBeat = 0;
    private int currentMeasure = 0;
    private int totalBeats = 0;
    private float nextBeatTime = 0f;
    private float nextSubBeatTime = 0f;
    private Coroutine metronomeCoroutine;

    // Singleton
    private static Metronome _instance;
    public static Metronome Instance => _instance;

    public enum TimeSignature
    {
        FourFour = 4,
        ThreeFour = 3,
        TwoFour = 2
    }

    void Awake()
    {
        // Configurar singleton
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        CalculateIntervals();
    }

    void Start()
    {
        if (startOnAwake)
        {
            StartMetronome();
        }
    }

    void CalculateIntervals()
    {
        // Calcular intervalo entre beats en segundos
        beatInterval = 60f / bpm;

        // Calcular subdivisiones (4 subdivisiones por beat para 16th notes)
        subBeatInterval = beatInterval / 4f;

        if (showDebug)
        {
            Debug.Log($"Metrónomo configurado - BPM: {bpm}, Beat Interval: {beatInterval:F3}s, SubBeat: {subBeatInterval:F3}s");
        }
    }

    public void StartMetronome()
    {
        if (isPlaying) return;

        isPlaying = true;
        currentBeat = 0;
        currentMeasure = 0;
        totalBeats = 0;
        nextBeatTime = Time.time;
        nextSubBeatTime = Time.time;

        metronomeCoroutine = StartCoroutine(MetronomeCoroutine());

        if (showDebug) Debug.Log("Metrónomo iniciado");
    }

    public void StopMetronome()
    {
        if (!isPlaying) return;

        isPlaying = false;
        if (metronomeCoroutine != null)
        {
            StopCoroutine(metronomeCoroutine);
            metronomeCoroutine = null;
        }

        if (showDebug) Debug.Log("Metrónomo detenido");
    }

    public void SetBPM(float newBPM)
    {
        bpm = newBPM;
        CalculateIntervals();

        if (showDebug) Debug.Log($"BPM cambiado a: {bpm}");
    }

    public void SetTimeSignature(TimeSignature newTimeSignature)
    {
        timeSignature = newTimeSignature;
        beatsPerMeasure = (int)newTimeSignature;

        if (showDebug) Debug.Log($"Time Signature cambiado a: {beatsPerMeasure}/4");
    }

    private IEnumerator MetronomeCoroutine()
    {
        while (isPlaying)
        {
            float currentTime = Time.time;

            // Procesar beats principales
            if (currentTime >= nextBeatTime)
            {
                currentBeat = (currentBeat % beatsPerMeasure) + 1;
                totalBeats++;

                if (currentBeat == 1)
                {
                    currentMeasure++;
                    OnMeasure?.Invoke(currentMeasure);
                }

                OnBeat?.Invoke(currentBeat);
                nextBeatTime += beatInterval;

                if (showDebug) Debug.Log($"BEAT: {currentBeat} | Measure: {currentMeasure} | Time: {currentTime:F3}");
            }

            // Procesar subdivisiones
            if (currentTime >= nextSubBeatTime)
            {
                int subBeatCount = Mathf.FloorToInt((currentTime - (nextBeatTime - beatInterval)) / subBeatInterval);
                OnSubBeat?.Invoke(subBeatCount);
                nextSubBeatTime += subBeatInterval;
            }

            yield return null;
        }
    }

    // Métodos de utilidad para sincronización
    public float GetBeatInterval()
    {
        return beatInterval;
    }

    public float GetSubBeatInterval()
    {
        return subBeatInterval;
    }

    public int GetCurrentBeat()
    {
        return currentBeat;
    }

    public int GetCurrentMeasure()
    {
        return currentMeasure;
    }

    public float GetTimeToNextBeat()
    {
        return nextBeatTime - Time.time;
    }

    public float GetTimeSinceLastBeat()
    {
        return Time.time - (nextBeatTime - beatInterval);
    }

    // Método para verificar si estamos en un momento específico del beat
    public bool IsOnBeat(float tolerance = 0.1f)
    {
        float timeSinceLastBeat = GetTimeSinceLastBeat();
        return timeSinceLastBeat <= tolerance || (beatInterval - timeSinceLastBeat) <= tolerance;
    }

    // Método para obtener el progreso actual dentro del beat (0 a 1)
    public float GetBeatProgress()
    {
        return GetTimeSinceLastBeat() / beatInterval;
    }

    void OnGUI()
    {
        if (showDebug)
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Label($"METRÓNOMO - BPM: {bpm}");
            GUILayout.Label($"Measure: {currentMeasure} | Beat: {currentBeat}");
            GUILayout.Label($"Next Beat: {GetTimeToNextBeat():F2}s");
            GUILayout.Label($"Beat Progress: {GetBeatProgress():P0}");
            GUILayout.Label($"Is Playing: {isPlaying}");
            GUILayout.EndArea();
        }
    }
}*/