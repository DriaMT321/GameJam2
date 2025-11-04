using UnityEngine;
using System.Collections.Generic;

public class LightColorManager : MonoBehaviour
{
    [Header("Referencias")]
    public AudioSource song;

    [Header("Materiales")]
    public Material blueMaterial;
    public Material whiteMaterial;
    public Material redMaterial;

    [Header("Spectrum Groups")]
    public GameObject blueSpectrumGroup;   // Grupo de objetos SimpleSpectrum azules
    public GameObject whiteSpectrumGroup;  // Grupo de objetos SimpleSpectrum blancos
    public GameObject redSpectrumGroup;    // Grupo de objetos SimpleSpectrum rojos

    [Header("Configuración Musical")]
    public float beatsPerMinute = 120f;
    public int beatsPerMeasure = 4;

    [Header("Breakdown Config")]
    public int breakdownStartMeasure = 44;
    public int breakdownEndMeasure = 51;

    private float beatDuration;
    private float measureDuration;
    private int currentBeat = 0;
    private int currentMeasure = 0;
    private bool isBlueMaterial = true;
    private bool isInBreakdown = false;
    private List<Renderer> targetRenderers = new List<Renderer>();

    void Start()
    {
        beatDuration = 60f / beatsPerMinute;
        measureDuration = beatDuration * beatsPerMeasure;

        FindTargetRenderers();
        SetMaterial(blueMaterial);
        ActivateSpectrumGroup(blueSpectrumGroup);

        Debug.Log($"Breakdown configurado: compás {breakdownStartMeasure} a {breakdownEndMeasure}");
    }

    void Update()
    {
        if (song == null || !song.isPlaying) return;

        int newBeat = Mathf.FloorToInt(song.time / beatDuration);

        if (newBeat != currentBeat)
        {
            currentBeat = newBeat;
            int newMeasure = (currentBeat / beatsPerMeasure) + 1;

            if (newMeasure != currentMeasure)
            {
                currentMeasure = newMeasure;
                bool wasInBreakdown = isInBreakdown;
                isInBreakdown = (currentMeasure >= breakdownStartMeasure && currentMeasure <= breakdownEndMeasure);

                if (isInBreakdown && !wasInBreakdown)
                {
                    Debug.Log($"INICIANDO BREAKDOWN - Compás {currentMeasure}");
                    SetMaterial(redMaterial);
                    ActivateSpectrumGroup(redSpectrumGroup);
                }
                else if (!isInBreakdown && wasInBreakdown)
                {
                    Debug.Log($"FINALIZANDO BREAKDOWN - Compás {currentMeasure}");
                    ToggleMaterial();
                }
                else if (!isInBreakdown && currentBeat % beatsPerMeasure == 0)
                {
                    ToggleMaterial();
                }
            }
        }
    }

    void FindTargetRenderers()
    {
        Renderer[] allRenderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);

        foreach (Renderer renderer in allRenderers)
        {
            if (renderer.sharedMaterial != null)
            {
                string materialName = renderer.sharedMaterial.name.Replace(" (Instance)", "");

                if (materialName == blueMaterial.name || materialName == whiteMaterial.name)
                {
                    targetRenderers.Add(renderer);
                }
            }
        }
    }

    void ToggleMaterial()
    {
        if (isInBreakdown) return;

        isBlueMaterial = !isBlueMaterial;
        Material newMaterial = isBlueMaterial ? blueMaterial : whiteMaterial;
        SetMaterial(newMaterial);

        ActivateSpectrumGroup(isBlueMaterial ? blueSpectrumGroup : whiteSpectrumGroup);

        Debug.Log($"Material cambiado a: {(isBlueMaterial ? "Azul" : "Blanco")} - Compás {currentMeasure}");
    }

    void SetMaterial(Material material)
    {
        foreach (Renderer renderer in targetRenderers)
        {
            if (renderer != null)
                renderer.material = material;
        }
    }

    void ActivateSpectrumGroup(GameObject activeGroup)
    {
        if (blueSpectrumGroup) blueSpectrumGroup.SetActive(activeGroup == blueSpectrumGroup);
        if (whiteSpectrumGroup) whiteSpectrumGroup.SetActive(activeGroup == whiteSpectrumGroup);
        if (redSpectrumGroup) redSpectrumGroup.SetActive(activeGroup == redSpectrumGroup);
    }

    void OnDisable()
    {
        SetMaterial(blueMaterial);
        ActivateSpectrumGroup(blueSpectrumGroup);
    }
}
