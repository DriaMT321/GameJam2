using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor; // Para usar SceneAsset en el Inspector
#endif
using System.Collections;

public class SimpleBossTimer : MonoBehaviour
{
    public NoteSpawner levelSpawner;
    public GameObject deathEffect;
    public AudioClip deathSound;
    public float deathTime = 157f;

    [Header("Configuración de escena al morir")]
#if UNITY_EDITOR
    public SceneAsset escenaDestino; // Permite elegir una escena desde el editor
#endif
    private string escenaDestinoNombre; // Nombre real para cargarla en runtime

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

#if UNITY_EDITOR
        // Guardamos el nombre real de la escena seleccionada
        if (escenaDestino != null)
            escenaDestinoNombre = escenaDestino.name;
#endif

        Invoke(nameof(Die), deathTime);
        Debug.Log($"⏰ Jefe morirá en {deathTime} segundos");
    }

    void Die()
    {
        // Efectos de muerte
        if (deathSound != null) audioSource.PlayOneShot(deathSound);
        if (deathEffect != null) Instantiate(deathEffect, transform.position, Quaternion.identity);

        // Mostrar panel de victoria (si existe)
        if (levelSpawner != null && levelSpawner.endGamePanel != null)
            levelSpawner.endGamePanel.SetActive(true);

        // Cargar escena elegida (si hay una definida)
        if (!string.IsNullOrEmpty(escenaDestinoNombre))
        {
            Debug.Log($"🔁 Cargando escena: {escenaDestinoNombre}");
            SceneManager.LoadScene(escenaDestinoNombre);
        }
        else
        {
            Debug.LogWarning("⚠️ No se ha asignado ninguna escena destino en el inspector.");
        }

        Destroy(gameObject, 2f);
        Debug.Log("🎯 Jefe eliminado por tiempo");
    }
}
