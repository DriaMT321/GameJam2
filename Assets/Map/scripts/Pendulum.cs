using UnityEngine;
using System.Collections;

public class MetronomePendulum_Beat : MonoBehaviour
{
    [Header("Configuración del metrónomo")]
    [Tooltip("Beats por minuto (BPM)")]
    public float bpm = 95f;

    [Tooltip("Ángulo máximo de la oscilación en grados")]
    public float maxAngle = 30f;

    [Tooltip("Número de subdivisión (1 a 8 en compás 4/4 con corcheas)")]
    [Range(1, 8)]
    public int subdivisionNumber = 1;

    [Tooltip("Duración total de un compás (en segundos)")]
    private float barDuration;

    private float subdivisionDuration;
    private float timer;
    private bool started = false;

    void Start()
    {
        // Duración de una negra
        float beatDuration = 60f / bpm;

        // Cada corchea dura la mitad de una negra
        subdivisionDuration = beatDuration / 2f;

        // Un compás 4/4 tiene 8 corcheas
        barDuration = subdivisionDuration * 8f;

        // Calcular el retraso inicial según la subdivisión seleccionada
        float startDelay = (subdivisionNumber - 1) * subdivisionDuration;
        StartCoroutine(StartAfterDelay(startDelay));

        // Pivote inicial a la izquierda
        transform.localRotation = Quaternion.Euler(0f, 0f, -maxAngle);
    }

    IEnumerator StartAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        started = true;
    }

    void Update()
    {
        if (!started) return;

        timer += Time.deltaTime;

        // Normalizar tiempo dentro del compás
        float normalizedTime = (timer % barDuration) / barDuration;

        // Movimiento senoidal (un ciclo por compás)
        float swing = Mathf.Sin(normalizedTime * Mathf.PI * 2f);

        // Aplicar rotación
        transform.localRotation = Quaternion.Euler(0f, 0f, swing * maxAngle);
    }
}
