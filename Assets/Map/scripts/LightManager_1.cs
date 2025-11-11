using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

public class LightColorManager : MonoBehaviour
{
    [Header("Referencias")]
    public AudioSource song;
    public Volume postProcessVolume;

    [Header("Spectrum Groups")]
    public GameObject blueSpectrumGroup;
    public GameObject whiteSpectrumGroup;
    public GameObject redSpectrumGroup;

    [Header("Configuración de Bloom")]
    public float baseBloomIntensity = 0.5f;
    public float peakBloomIntensity = 2f;
    public Color blueBloomColor = Color.blue;
    public Color whiteBloomColor = Color.white;
    public Color redBloomColor = Color.red;

    [Header("Configuración de Spectrum")]
    public float baseSpectrumIntensity = 1f;
    public float peakSpectrumIntensity = 3f;

    [Header("Configuración Musical")]
    public float beatsPerMinute = 120f;
    public int beatsPerMeasure = 4;

    [Header("Configuración Parpadeo")]
    public float pulseDuration = 0.1f;

    [Header("Breakdown Config")]
    public int breakdownStartMeasure = 44;
    public int breakdownEndMeasure = 51;

    private float beatDuration;
    private float measureDuration;
    private int currentBeat = 0;
    private int currentMeasure = 0;
    private bool isBlueColor = true;
    private bool isInBreakdown = false;
    private Bloom bloom;
    private Coroutine pulseCoroutine;

    // Para controlar los espectros
    private List<SimpleSpectrum> blueSpectrums = new List<SimpleSpectrum>();
    private List<SimpleSpectrum> whiteSpectrums = new List<SimpleSpectrum>();
    private List<SimpleSpectrum> redSpectrums = new List<SimpleSpectrum>();
    [System.Serializable]
    public class PulseInterval
    {
        public int startMeasure;
        public int endMeasure;
        public PulseMode mode;
    }

    public enum PulseMode
    {
        DoubleOnFirstBeat, // doble pulso solo en el primer tiempo
        EveryBeat          // pulso en cada tiempo
    }

    [Header("Configuración de pulsos por intervalos")]
    public List<PulseInterval> pulseIntervals = new List<PulseInterval>();



    void Start()
    {
        beatDuration = 60f / beatsPerMinute;
        measureDuration = beatDuration * beatsPerMeasure;

        // Configurar Bloom
        SetupBloom();

        // Configurar Spectrum Groups
        SetupSpectrumGroups();

        // Activar grupo inicial
        ActivateSpectrumGroup(blueSpectrumGroup);
        SetBloomColor(blueBloomColor);

        Debug.Log($"Breakdown configurado: compás {breakdownStartMeasure} a {breakdownEndMeasure}");
    }

    void SetupBloom()
    {
        if (postProcessVolume != null && postProcessVolume.profile.TryGet<Bloom>(out bloom))
        {
            bloom.intensity.value = baseBloomIntensity;
            bloom.active = true;
            Debug.Log("✅ Bloom configurado correctamente");
        }
        else
        {
            Debug.LogError("❌ No se encontró Bloom en el Volume");
        }
    }

    void SetupSpectrumGroups()
    {
        // Recolectar componentes SimpleSpectrum de cada grupo
        if (blueSpectrumGroup != null)
            blueSpectrums.AddRange(blueSpectrumGroup.GetComponentsInChildren<SimpleSpectrum>());
        if (whiteSpectrumGroup != null)
            whiteSpectrums.AddRange(whiteSpectrumGroup.GetComponentsInChildren<SimpleSpectrum>());
        if (redSpectrumGroup != null)
            redSpectrums.AddRange(redSpectrumGroup.GetComponentsInChildren<SimpleSpectrum>());

        Debug.Log($"Spectrums - Azul: {blueSpectrums.Count}, Blanco: {whiteSpectrums.Count}, Rojo: {redSpectrums.Count}");
    }

    void Update()
    {
        if (song == null || !song.isPlaying) return;

        int newBeat = Mathf.FloorToInt(song.time / beatDuration);

        if (newBeat != currentBeat)
        {
            currentBeat = newBeat;

            HandleBeatPulses();

            int newMeasure = (currentBeat / beatsPerMeasure) + 1;

            if (newMeasure != currentMeasure)
            {
                currentMeasure = newMeasure;
                bool wasInBreakdown = isInBreakdown;
                isInBreakdown = (currentMeasure >= breakdownStartMeasure && currentMeasure <= breakdownEndMeasure);

                if (isInBreakdown && !wasInBreakdown)
                {
                    Debug.Log($"INICIANDO BREAKDOWN - Compás {currentMeasure}");
                    SetBloomColor(redBloomColor);
                    ActivateSpectrumGroup(redSpectrumGroup);
                }
                else if (!isInBreakdown && wasInBreakdown)
                {
                    Debug.Log($"FINALIZANDO BREAKDOWN - Compás {currentMeasure}");
                    ToggleColor();
                }
                else if (!isInBreakdown && currentBeat % beatsPerMeasure == 0)
                {
                    ToggleColor();
                }
            }
        }
    }

    void HandleBeatPulses()
    {
        int beatInMeasure = currentBeat % beatsPerMeasure;

        PulseMode mode = GetCurrentPulseMode(currentMeasure);

        switch (mode)
        {
            case PulseMode.DoubleOnFirstBeat:
                if (beatInMeasure == 0 || beatInMeasure == 2) // Primer Y tercer beat
                {
                    // Pulso doble en el primer y tercer beat
                    PulseEffects();
                    StartCoroutine(DelayedPulse(beatDuration * 0.5f));
                }
                break;

            case PulseMode.EveryBeat:
                // Pulso en todos los beats del compás
                PulseEffects();
                break;
        }
    }
    PulseMode GetCurrentPulseMode(int measure)
    {
        foreach (var interval in pulseIntervals)
        {
            if (measure >= interval.startMeasure && measure <= interval.endMeasure)
            {
                return interval.mode;
            }
        }

        // Valor por defecto si no está en ningún intervalo
        return PulseMode.EveryBeat;
    }

    System.Collections.IEnumerator DelayedPulse(float delay)
    {
        yield return new WaitForSeconds(delay);
        PulseEffects();
    }


    void PulseEffects()
    {
        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
        }

        pulseCoroutine = StartCoroutine(PulseCoroutine());
    }

    System.Collections.IEnumerator PulseCoroutine()
    {
        float elapsedTime = 0f;

        while (elapsedTime < pulseDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / pulseDuration;

            // Calcular intensidad del pulso
            float intensity;
            if (progress < 0.3f)
            {
                intensity = Mathf.Lerp(baseBloomIntensity, peakBloomIntensity, progress / 0.3f);
            }
            else
            {
                intensity = Mathf.Lerp(peakBloomIntensity, baseBloomIntensity, (progress - 0.3f) / 0.7f);
            }

            // Aplicar pulso al Bloom
            if (bloom != null)
            {
                bloom.intensity.value = intensity;
            }

            // Aplicar pulso a los espectros activos
            PulseActiveSpectrums(intensity);

            yield return null;
        }

        // Restaurar intensidades base
        if (bloom != null)
        {
            bloom.intensity.value = baseBloomIntensity;
        }
        SetSpectrumIntensity(baseSpectrumIntensity);

        pulseCoroutine = null;
    }

    void PulseActiveSpectrums(float bloomIntensity)
    {
        // Convertir intensidad de Bloom a intensidad de Spectrum
        float spectrumIntensity = Mathf.Lerp(baseSpectrumIntensity, peakSpectrumIntensity,
            (bloomIntensity - baseBloomIntensity) / (peakBloomIntensity - baseBloomIntensity));

        SetSpectrumIntensity(spectrumIntensity);
    }

    void SetSpectrumIntensity(float intensity)
    {
        // Aplicar intensidad a los espectros activos
        List<SimpleSpectrum> activeSpectrums = GetActiveSpectrums();
        foreach (SimpleSpectrum spectrum in activeSpectrums)
        {
            if (spectrum != null)
            {
                // Dependiendo de cómo esté implementado SimpleSpectrum, ajustar la intensidad
                AdjustSpectrumIntensity(spectrum, intensity);
            }
        }
    }

    void AdjustSpectrumIntensity(SimpleSpectrum spectrum, float intensity)
    {
        // Intentar diferentes métodos comunes para ajustar la intensidad
        // Método 1: Ajustar escala (común en visualizadores de espectro)
        if (spectrum.transform != null)
        {
            spectrum.transform.localScale = Vector3.one * intensity;
        }

        // Método 2: Ajustar materiales/colores si están disponibles
        Renderer renderer = spectrum.GetComponent<Renderer>();
        if (renderer != null)
        {
            // Intentar ajustar emisión o color
            Material mat = renderer.material;
            if (mat != null && mat.HasProperty("_EmissionColor"))
            {
                Color currentEmission = mat.GetColor("_EmissionColor");
                mat.SetColor("_EmissionColor", currentEmission * intensity);
            }
        }
    }

    List<SimpleSpectrum> GetActiveSpectrums()
    {
        if (isInBreakdown) return redSpectrums;
        return isBlueColor ? blueSpectrums : whiteSpectrums;
    }

    void ToggleColor()
    {
        if (isInBreakdown) return;

        isBlueColor = !isBlueColor;
        Color newBloomColor = isBlueColor ? blueBloomColor : whiteBloomColor;
        GameObject newSpectrumGroup = isBlueColor ? blueSpectrumGroup : whiteSpectrumGroup;

        SetBloomColor(newBloomColor);
        ActivateSpectrumGroup(newSpectrumGroup);

        Debug.Log($"Color cambiado a: {(isBlueColor ? "Azul" : "Blanco")} - Compás {currentMeasure}");
    }

    void SetBloomColor(Color color)
    {
        if (bloom != null)
        {
            bloom.tint.value = color;
            Debug.Log($"🎨 Bloom color cambiado a {color}");
        }
    }


    void ActivateSpectrumGroup(GameObject activeGroup)
    {
        // Desactivar todos los grupos primero
        if (blueSpectrumGroup != null)
        {
            blueSpectrumGroup.SetActive(activeGroup == blueSpectrumGroup);
        }
        if (whiteSpectrumGroup != null)
        {
            whiteSpectrumGroup.SetActive(activeGroup == whiteSpectrumGroup);
        }
        if (redSpectrumGroup != null)
        {
            redSpectrumGroup.SetActive(activeGroup == redSpectrumGroup);
        }

        // Asegurar intensidad base en el grupo activado
        SetSpectrumIntensity(baseSpectrumIntensity);

        Debug.Log($"Spectrum Group activado: {activeGroup?.name ?? "None"}");
    }

    void OnDisable()
    {
        // Restaurar configuración inicial
        SetBloomColor(blueBloomColor);
        if (bloom != null)
        {
            bloom.intensity.value = baseBloomIntensity;
        }
        ActivateSpectrumGroup(blueSpectrumGroup);
        SetSpectrumIntensity(baseSpectrumIntensity);

        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
        }
    }

    void OnGUI()
    {
        if (bloom != null)
        {
            GUI.Label(new Rect(10, 10, 300, 20), $"Bloom Intensity: {bloom.intensity.value:F2}");
            GUI.Label(new Rect(10, 30, 300, 20), $"Compás: {currentMeasure} - Beat: {currentBeat % beatsPerMeasure + 1}");

            string activeGroup = isInBreakdown ? "Rojo" : (isBlueColor ? "Azul" : "Blanco");
            GUI.Label(new Rect(10, 50, 300, 20), $"Spectrum Group: {activeGroup}");
        }
    }
}