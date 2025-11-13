using UnityEngine;
using System.Collections;

public class MetronomePendulumHor_INV : MonoBehaviour
{
    [Header("Configuración del metrónomo")]
    [Tooltip("Beats por minuto (BPM)")]
    public float bpm = 95f;

    [Tooltip("Ángulo máximo de la oscilación en grados")]
    public float maxAngle = 30f;

    [Tooltip("Número de subdivisión (1 a 8 en compás 4/4 con corcheas)")]
    [Range(1, 8)]
    public int subdivisionNumber = 1;

    private float barDuration;
    private float subdivisionDuration;
    private float timer;
    private bool started = false;

    void Start()
    {
        // Duración de una negra
        float beatDuration = 60f / bpm;

        // Cada corchea = media negra
        subdivisionDuration = beatDuration / 2f;

        // Un compás 4/4 tiene 8 corcheas
        barDuration = subdivisionDuration * 8f;

        // Retraso inicial según la subdivisión (1 = sin retraso)
        float startDelay = (subdivisionNumber - 1) * subdivisionDuration;
        StartCoroutine(StartAfterDelay(startDelay));

        // Posición inicial: echada hacia adelante (inverso)
        transform.localRotation = Quaternion.Euler(maxAngle, 0f, 0f);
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

        // Normalizar el tiempo dentro del compás
        float normalizedTime = (timer % barDuration) / barDuration;

        // Movimiento senoidal invertido (adelante→atrás→adelante)
        float swing = -Mathf.Sin(normalizedTime * Mathf.PI * 2f);

        // Oscilación en eje X (adelante ↔ atrás)
        transform.localRotation = Quaternion.Euler(swing * maxAngle, 0f, 0f);
    }
}
