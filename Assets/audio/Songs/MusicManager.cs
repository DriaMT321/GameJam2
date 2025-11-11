using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MusicManager : MonoBehaviour
{
    [Header("Configuración de música")]
    public AudioSource audioSource;
    public List<AudioClip> musicClips;

    [Header("Opciones")]
    public bool playOnStart = true;
    public bool loopMusic = true;
    public float fadeDuration = 2f;  // Duración de fade-in y fade-out

    private int lastIndex = -1;
    private Coroutine fadeCoroutine;

    void Start()
    {
        if (playOnStart)
        {
            PlayRandomSong();
        }
    }

    public void PlayRandomSong()
    {
        if (musicClips.Count == 0 || audioSource == null)
        {
            Debug.LogWarning("No hay canciones o AudioSource asignado");
            return;
        }

        // Elegir canción aleatoria que no sea la misma que la anterior
        int index;
        do
        {
            index = Random.Range(0, musicClips.Count);
        } while (musicClips.Count > 1 && index == lastIndex);

        lastIndex = index;

        // Si ya hay una canción sonando, hacer fade-out antes de cambiar
        if (audioSource.isPlaying)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeOutAndIn(musicClips[index]));
        }
        else
        {
            // Si no hay canción sonando, solo fade-in
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeInClip(musicClips[index]));
        }
    }

    private IEnumerator FadeInClip(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.volume = 0f;
        audioSource.Play();

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        audioSource.volume = 1f;

        // Programar siguiente canción si loop está activo
        if (loopMusic)
        {
            CancelInvoke(nameof(PlayRandomSong));
            Invoke(nameof(PlayRandomSong), audioSource.clip.length);
        }
    }

    private IEnumerator FadeOutAndIn(AudioClip newClip)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        // Fade-out
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = 0f;

        // Fade-in de la nueva canción
        yield return StartCoroutine(FadeInClip(newClip));
    }
}
