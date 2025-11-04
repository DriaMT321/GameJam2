using UnityEngine;
using System.Collections;

public class MetronomePendulum_Beat : MonoBehaviour
{
    [Header("Configuración del metrónomo")]
    [Tooltip("Beats por minuto (BPM)")]
    public float bpm = 95f;

    [Tooltip("Ángulo máximo de la oscilación en grados")]
    public float maxAngle = 30f;

    [Tooltip("Número del beat (1 a 4 en compás 4/4)")]
    [Range(1, 4)]
    public int beatNumber = 1;

    [Tooltip("Tiempo que tarda en oscilar completamente (1 compás completo)")]
    private float barDuration;

    private float beatDuration;
    private float timer;
    private bool started = false;

    void Start()
    {
        beatDuration = 60f / bpm;
        barDuration = beatDuration * 4f; // duración de un compás

        // Calcular retraso inicial según el beat correspondiente
        float startDelay = (beatNumber - 1) * beatDuration;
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

        // Normalizamos el tiempo dentro del compás
        float normalizedTime = (timer % barDuration) / barDuration;

        // Movimiento seno para la oscilación (1 ciclo completo por compás)
        float swing = Mathf.Sin(normalizedTime * Mathf.PI * 2f);

        // Aplicar rotación
        transform.localRotation = Quaternion.Euler(0f, 0f, swing * maxAngle);
    }
}
