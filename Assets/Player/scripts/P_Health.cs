using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int maxHealth = 100;

    [Header("Regeneración de Salud")]
    public float regenerationDelay = 2f; // Tiempo antes de empezar a regenerar
    public float regenerationRate = 1f; // Salud por segundo
    public float regenerationInterval = 0.1f; // Intervalo entre regeneraciones

    [Header("UI References")]
    public TextMeshPro healthText;
    public Image healthBar;
    public GameObject deathScreen;
    public GameObject deathVideo;

    [Header("Efectos")]
    public GameObject hitEffect;
    public AudioClip hitSound;
    public AudioClip deathSound;
    public AudioClip healSound; // Sonido al regenerar salud

    [Header("Efectos de Cámara")]
    public CameraGlitchEffect cameraGlitch;

    [Header("Referencias")]
    public AudioSource levelMusic;

    private int currentHealth;
    private bool isInvincible = false;
    private AudioSource audioSource;
    private Coroutine regenerationCoroutine;
    private float timeSinceLastDamage = 0f;
    private bool isRegenerating = false;

    void Start()
    {
        currentHealth = maxHealth;
        audioSource = GetComponent<AudioSource>();

        // Buscar CameraGlitchEffect en los hijos (la cámara)
        if (cameraGlitch == null)
        {
            cameraGlitch = GetComponentInChildren<CameraGlitchEffect>();
            if (cameraGlitch == null)
            {
                Debug.LogWarning("No se encontró CameraGlitchEffect en los hijos del jugador");
            }
        }

        if (levelMusic == null)
        {
            NoteSpawner noteSpawner = FindAnyObjectByType<NoteSpawner>();
            if (noteSpawner != null)
            {
                levelMusic = noteSpawner.song;
            }

            if (levelMusic == null)
            {
                levelMusic = FindAnyObjectByType<AudioSource>();
            }
        }

        UpdateHealthUI();

        if (deathScreen != null)
            deathScreen.SetActive(false);
    }

    void Update()
    {
        // No hacer nada si está muerto
        if (currentHealth <= 0) return;

        // Contar el tiempo desde el último daño si no estamos en máxima salud
        if (currentHealth < maxHealth && !isRegenerating)
        {
            timeSinceLastDamage += Time.deltaTime;

            // Iniciar regeneración si ha pasado el tiempo de delay
            if (timeSinceLastDamage >= regenerationDelay && regenerationCoroutine == null)
            {
                StartRegeneration();
            }
        }
    }

    public void TakeDamage(int damage = 1)
    {
        if (isInvincible || currentHealth <= 0) return;

        // Detener la regeneración actual
        if (regenerationCoroutine != null)
        {
            StopCoroutine(regenerationCoroutine);
            regenerationCoroutine = null;
            isRegenerating = false;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        // Reiniciar contador de regeneración
        timeSinceLastDamage = 0f;


        // Efectos de daño
        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        if (hitSound != null && audioSource != null)
            audioSource.PlayOneShot(hitSound);

        // Activar efecto de glitch en la cámara
        if (cameraGlitch != null)
        {
            Debug.Log("Activando efecto glitch");
            cameraGlitch.TriggerGlitchEffect();
        }
        else
        {
            Debug.LogWarning("cameraGlitch es null");
        }
        UpdateHealthUI();
        if (currentHealth <= 0)
        {
            Die();
        }
    }


    void StartRegeneration()
    {
        isRegenerating = true;
        regenerationCoroutine = StartCoroutine(RegenerationCoroutine());
    }

    private System.Collections.IEnumerator RegenerationCoroutine()
    {
        Debug.Log("Iniciando regeneración de salud");

        while (currentHealth < maxHealth && currentHealth > 0) // Agregar verificación de que no esté muerto
        {
            yield return new WaitForSeconds(regenerationInterval);

            // Verificar nuevamente que no esté muerto antes de curar
            if (currentHealth <= 0) break;

            // Regenerar salud
            Heal(1);

            // Reproducir sonido de curación si existe
            if (healSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(healSound);
            }

            // Si llegamos a salud máxima, salir del bucle
            if (currentHealth >= maxHealth)
            {
                break;
            }
        }

        Debug.Log("Regeneración completada o interrumpida");
        isRegenerating = false;
        regenerationCoroutine = null;
    }
    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Connection: " + currentHealth;
        }

        if (healthBar != null)
        {
            healthBar.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        //activar el cursor al morir
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Jugador murió!");

        // Detener la regeneración si está activa
        if (regenerationCoroutine != null)
        {
            StopCoroutine(regenerationCoroutine);
            regenerationCoroutine = null;
        }

        StopAllCoroutines();

        // Detener la música del nivel
        if (levelMusic != null && levelMusic.isPlaying)
        {
            levelMusic.Stop();
            Debug.Log("Música del nivel detenida");
        }

        // Reproducir sonido de muerte
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);
            Debug.Log("Sonido de muerte reproducido");
        }

        // Mostrar pantalla de muerte
        if (deathScreen != null)
            deathScreen.SetActive(true);

        // Desactivar controles del jugador
        PlayerShooting shooting = GetComponent<PlayerShooting>();
        if (shooting != null)
            shooting.enabled = false;

        // Desactivar movimiento también si existe
        MonoBehaviour movement = GetComponent<MonoBehaviour>();
        if (movement != null && movement.GetType().Name.Contains("Movement"))
            movement.enabled = false;

        if (deathVideo != null)
        {
            deathVideo.SetActive(true);
            Debug.Log("DeathVideo activado");
        }


    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Método para curar al jugador
    public void Heal(int healAmount)
    {
        float previousHealth = currentHealth;
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);

        // Si se curó, actualizar UI
        if (currentHealth > previousHealth)
        {
            UpdateHealthUI();
        }
    }

    // Método para reiniciar salud
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        isInvincible = false;

        // Reiniciar regeneración
        timeSinceLastDamage = 0f;
        isRegenerating = false;
        if (regenerationCoroutine != null)
        {
            StopCoroutine(regenerationCoroutine);
            regenerationCoroutine = null;
        }
    }

    public bool IsAlive()
    {
        return currentHealth > 0;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    // Método público para forzar la regeneración
    public void ForceStartRegeneration()
    {
        if (regenerationCoroutine != null)
        {
            StopCoroutine(regenerationCoroutine);
        }
        StartRegeneration();
    }

    // Método público para detener la regeneración
    public void StopRegeneration()
    {
        if (regenerationCoroutine != null)
        {
            StopCoroutine(regenerationCoroutine);
            regenerationCoroutine = null;
            isRegenerating = false;
        }
        timeSinceLastDamage = 0f;
    }
}