/*using UnityEngine;

public class LevelRhythmConfig : MonoBehaviour
{
    [Header("Configuración Rítmica del Nivel")]
    public float levelBPM = 120f;
    public Metronome.TimeSignature levelTimeSignature = Metronome.TimeSignature.FourFour;
    public AudioClip levelMusic;

    void Start()
    {
        ConfigureLevelRhythm();
    }

    void ConfigureLevelRhythm()
    {
        Metronome metronome = Metronome.Instance;
        if (metronome != null)
        {
            metronome.SetBPM(levelBPM);
            metronome.SetTimeSignature(levelTimeSignature);
            metronome.StartMetronome();
        }

        // Reproducir música del nivel si existe
        if (levelMusic != null)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.clip = levelMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
}*/