using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ObjectGroupManager : MonoBehaviour
{
    [Header("Referencias")]
    public AudioMetronome metronome;

    [Header("Subgrupos de Objetos")]
    public List<GameObject> groupA1 = new List<GameObject>();
    public List<GameObject> groupB1 = new List<GameObject>();
    public List<GameObject> groupA2 = new List<GameObject>();
    public List<GameObject> groupB2 = new List<GameObject>();

    [System.Serializable]
    public class QuarterNoteInterval
    {
        [Tooltip("Negra inicial donde comienza este intervalo")]
        public int startQuarterNote = 0;

        [Tooltip("Negra final donde termina este intervalo")]
        public int endQuarterNote = 4;

        [Tooltip("Estado de los grupos durante este intervalo")]
        public GroupState groupState;
    }

    public enum GroupState
    {
        SequentialPattern,
        AllGroupsOn,
        AllGroupsOff
    }

    [Header("Configuración por Negras")]
    [Tooltip("Define en qué rangos de negras se activa cada estado")]
    public List<QuarterNoteInterval> quarterNoteIntervals = new List<QuarterNoteInterval>();

    [Header("Configuración de Timing")]
    [Tooltip("Duración de una corchea en segundos")]
    public float eighthNoteDuration = 0.316f;

    [Header("Debug")]
    public bool showDebugInfo = true;

    private int currentQuarterNote = 0;
    private GroupState currentState;
    private Coroutine sequenceCoroutine;

    private bool isA1Active = false;
    private bool isB1Active = false;
    private bool isA2Active = false;
    private bool isB2Active = false;

    void Start()
    {
        if (metronome == null)
        {
            Debug.LogError("❌ ObjectGroupManager: No se asignó referencia al AudioMetronome");
            return;
        }

        metronome.OnQuarterNote += OnQuarterNoteChanged;

        currentQuarterNote = metronome.CurrentQuarterNote;
        ApplyGroupStateForCurrentQuarterNote();

        Debug.Log($"✅ ObjectGroupManager iniciado - Negra actual: {currentQuarterNote}");
    }

    void OnQuarterNoteChanged(int quarterNote)
    {
        currentQuarterNote = quarterNote;

        // Aplicar estado en cada negra (no solo en múltiplos de 4)
        ApplyGroupStateForCurrentQuarterNote();

        if (showDebugInfo && quarterNote % 4 == 0)
        {
            Debug.Log($"🔄 Negra {quarterNote} - Estado: {currentState}");
        }
    }

    void ApplyGroupStateForCurrentQuarterNote()
    {
        QuarterNoteInterval interval = GetIntervalForQuarterNote(currentQuarterNote);

        if (interval != null)
        {
            if (currentState != interval.groupState)
            {
                ApplyGroupState(interval.groupState);
            }
        }
        else
        {
            // Si no hay intervalo definido, usar estado por defecto
            if (currentState != GroupState.AllGroupsOff)
            {
                ApplyGroupState(GroupState.AllGroupsOff);
            }
        }
    }

    QuarterNoteInterval GetIntervalForQuarterNote(int quarterNote)
    {
        foreach (var interval in quarterNoteIntervals)
        {
            if (quarterNote >= interval.startQuarterNote && quarterNote <= interval.endQuarterNote)
            {
                return interval;
            }
        }
        return null;
    }

    void ApplyGroupState(GroupState state)
    {
        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

        currentState = state;

        switch (state)
        {
            case GroupState.SequentialPattern:
                StartSequencePattern();
                break;

            case GroupState.AllGroupsOn:
                SetAllGroupsActive(true);
                break;

            case GroupState.AllGroupsOff:
                SetAllGroupsActive(false);
                break;
        }

        if (showDebugInfo)
        {
            Debug.Log($"🎯 Estado aplicado: {state} en negra {currentQuarterNote}");
        }
    }

    void StartSequencePattern()
    {
        if (sequenceCoroutine != null)
            StopCoroutine(sequenceCoroutine);

        sequenceCoroutine = StartCoroutine(SequencePatternCoroutine());
    }

    IEnumerator SequencePatternCoroutine()
    {
        // FASE 1: A1 se enciende al inicio, B2 se apaga
        SetGroupActive(groupB2, false);
        SetGroupActive(groupA1, true);
        isB2Active = false;
        isA1Active = true;
        if (showDebugInfo) Debug.Log("🔵 A1 ON - B2 OFF - Inicio de secuencia");

        // Esperar una corchea
        yield return new WaitForSeconds(eighthNoteDuration);

        // FASE 2: B1 se enciende, A1 se apaga
        SetGroupActive(groupA1, false);
        SetGroupActive(groupB1, true);
        isA1Active = false;
        isB1Active = true;
        if (showDebugInfo) Debug.Log("🔵 B1 ON - A1 OFF");

        // Calcular tiempo hasta la mitad (2 negras desde el inicio)
        float timeToHalf = (metronome.QuarterNoteDuration * 2f) - eighthNoteDuration;
        if (timeToHalf > 0)
        {
            yield return new WaitForSeconds(timeToHalf);
        }

        // FASE 3: A2 se enciende, B1 se apaga
        SetGroupActive(groupB1, false);
        SetGroupActive(groupA2, true);
        isB1Active = false;
        isA2Active = true;
        if (showDebugInfo) Debug.Log("🟡 A2 ON - B1 OFF");

        // Esperar una corchea
        yield return new WaitForSeconds(eighthNoteDuration);

        // FASE 4: B2 se enciende, A2 se apaga
        SetGroupActive(groupA2, false);
        SetGroupActive(groupB2, true);
        isA2Active = false;
        isB2Active = true;
        if (showDebugInfo) Debug.Log("🟡 B2 ON - A2 OFF");

        // Calcular tiempo restante hasta completar 4 negras
        float elapsedTime = (metronome.QuarterNoteDuration * 2f) + eighthNoteDuration;
        float totalSequenceTime = metronome.QuarterNoteDuration * 4f;
        float timeRemaining = totalSequenceTime - elapsedTime;

        if (timeRemaining > 0)
        {
            yield return new WaitForSeconds(timeRemaining);
        }

        // FASE 5: Apagar B2 al final
        SetGroupActive(groupB2, false);
        isB2Active = false;

        if (showDebugInfo) Debug.Log("⚫ B2 OFF - Fin de secuencia");

        sequenceCoroutine = null;
    }

    void SetAllGroupsActive(bool active)
    {
        SetGroupActive(groupA1, active);
        SetGroupActive(groupA2, active);
        SetGroupActive(groupB1, active);
        SetGroupActive(groupB2, active);

        isA1Active = active;
        isA2Active = active;
        isB1Active = active;
        isB2Active = active;
    }

    void SetGroupActive(List<GameObject> group, bool active)
    {
        foreach (GameObject obj in group)
        {
            if (obj != null)
            {
                obj.SetActive(active);
            }
        }
    }

    [ContextMenu("Buscar Objetos por Tag A1")]
    void FindA1ObjectsByTag()
    {
        groupA1.Clear();
        GameObject[] foundObjects = GameObject.FindGameObjectsWithTag("A1");
        groupA1.AddRange(foundObjects);
        Debug.Log($"Encontrados {groupA1.Count} objetos con tag 'A1'");
    }

    [ContextMenu("Buscar Objetos por Tag B1")]
    void FindB1ObjectsByTag()
    {
        groupB1.Clear();
        GameObject[] foundObjects = GameObject.FindGameObjectsWithTag("B1");
        groupB1.AddRange(foundObjects);
        Debug.Log($"Encontrados {groupB1.Count} objetos con tag 'B1'");
    }

    [ContextMenu("Buscar Objetos por Tag A2")]
    void FindA2ObjectsByTag()
    {
        groupA2.Clear();
        GameObject[] foundObjects = GameObject.FindGameObjectsWithTag("A2");
        groupA2.AddRange(foundObjects);
        Debug.Log($"Encontrados {groupA2.Count} objetos con tag 'A2'");
    }

    [ContextMenu("Buscar Objetos por Tag B2")]
    void FindB2ObjectsByTag()
    {
        groupB2.Clear();
        GameObject[] foundObjects = GameObject.FindGameObjectsWithTag("B2");
        groupB2.AddRange(foundObjects);
        Debug.Log($"Encontrados {groupB2.Count} objetos con tag 'B2'");
    }

    void OnDisable()
    {
        if (metronome != null)
        {
            metronome.OnQuarterNote -= OnQuarterNoteChanged;
        }

        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
        }
    }

    void OnGUI()
    {
        if (showDebugInfo && metronome != null)
        {
            int yPos = 200;
            GUI.Label(new Rect(10, yPos, 400, 20), $"Object Groups - Negra: {currentQuarterNote}");
            GUI.Label(new Rect(10, yPos + 20, 400, 20), $"Tempo: {metronome.GetCurrentTempoInfo()}");
            GUI.Label(new Rect(10, yPos + 40, 400, 20), $"Estado: {currentState}");
            GUI.Label(new Rect(10, yPos + 60, 400, 20), $"A1: {isA1Active} | B1: {isB1Active} | A2: {isA2Active} | B2: {isB2Active}");
            GUI.Label(new Rect(10, yPos + 80, 400, 20), $"Conteo - A1:{groupA1.Count} B1:{groupB1.Count} A2:{groupA2.Count} B2:{groupB2.Count}");
        }
    }
}