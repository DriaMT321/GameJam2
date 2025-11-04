using UnityEngine;

public class BossHealth : MonoBehaviour, IEnemyHealth
{
    [Header("Configuración del Jefe")]
    public GameObject deathEffect;
    public AudioClip deathSound;

    [Header("Referencias")]
    public NoteSpawner levelSpawner; // Referencia al spawner que controla el nivel
    public GameObject endGamePanel;   // Referencia directa al panel de victoria
    private PlayerScoreSystem playerScore;
    private bool isDead = false;
    private bool canTakeDamage = false;
    private AudioSource audioSource;

    void Start()
    {
        playerScore = FindAnyObjectByType<PlayerScoreSystem>();
        audioSource = GetComponent<AudioSource>();

        // Si no tiene AudioSource, agregar uno
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Buscar el NoteSpawner si no está asignado
        if (levelSpawner == null)
        {
            levelSpawner = FindAnyObjectByType<NoteSpawner>();
        }
    }

    public void OnHit(Vector3 hitPoint, Collider hitCollider)
    {
        if (isDead || !canTakeDamage) return;

        // El jefe muere de un golpe siempre
        if (playerScore != null)
        {
            // Dar más puntos por matar al jefe
            playerScore.AddPoints(false, hitPoint); // Siempre cuenta como bodyshot
        }

        Die(hitPoint);
    }

    public void ProcessHit(RaycastHit hit)
    {
        if (isDead || !canTakeDamage) return;
        OnHit(hit.point, hit.collider);
    }

    void Die(Vector3 hitPoint)
    {
        isDead = true;

        // Reproducir sonido de muerte
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        // Efecto visual de muerte
        if (deathEffect != null)
        {
            GameObject effectInstance = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(effectInstance, 2f);
        }

        Debug.Log("Jefe eliminado!");

        // Activar pantalla de nivel terminado
        if (levelSpawner != null && levelSpawner.endGamePanel != null)
        {
            levelSpawner.endGamePanel.SetActive(true);

            // Esperar y cargar menú principal
            levelSpawner.Invoke("LoadMainMenu", 10f);
        }
        else
        {
            Debug.LogWarning("No se encontró NoteSpawner o endGamePanel");
        }

        // Destruir el jefe después de un breve delay
        Destroy(gameObject, 2f);
    }
    public void SetCanTakeDamage(bool canTakeDamage)
    {
        this.canTakeDamage = canTakeDamage;
        Debug.Log("Jefe puede recibir daño: " + canTakeDamage);
    }

    // Método para activar cuando termine la canción
    public void ActivateBoss()
    {
        SetCanTakeDamage(true);
        Debug.Log("Jefe activado - Listo para recibir daño");
    }
}