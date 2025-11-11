using UnityEngine;

public class ES_Health : MonoBehaviour, IEnemyHealth
{
    [Header("Componentes del Enemigo")]
    public string headTag = "Head";
    public string bodyTag = "Body";
    public GameObject deathEffect;

    [Header("Configuración de Salud")]
    public int maxHealth = 3;
    public int currentHealth = 3;

    [Header("Daño por Balas")]
    public int bodyDamage = 1;
    public int headDamage = 3; // Headshot = más daño

    [Header("Sonidos")]
    public AudioClip deathSound;
    public AudioClip hitSound;

    [Header("Referencias")]
    public Transform headTransform;
    public Collider headCollider;
    public Collider bodyCollider;

    private PlayerScoreSystem playerScore;
    private bool isDead = false;
    private bool canTakeDamage = false;
    private E_Shooting enemyShooting;
    private AudioSource audioSource;

    void Start()
    {
        currentHealth = maxHealth;
        playerScore = FindAnyObjectByType<PlayerScoreSystem>();
        enemyShooting = GetComponent<E_Shooting>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        if (headCollider == null)
        {
            headCollider = FindHeadCollider();
        }
    }

    // NUEVO MÉTODO PARA BALAS
    public void TakeBulletDamage(int damage, Vector3 hitPoint, Collider hitCollider)
    {
        if (isDead || !canTakeDamage) return;

        // Determinar si es headshot y calcular daño
        bool isHeadshot = IsHeadshot(hitCollider);
        int finalDamage = isHeadshot ? headDamage : bodyDamage;

        // Aplicar daño
        currentHealth -= finalDamage;
        currentHealth = Mathf.Max(0, currentHealth);

        // Efectos de sonido de impacto
        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        // Sistema de puntos
        // En el método TakeBulletDamage del ES_Health, cambia esta parte:
        if (playerScore != null)
        {
            // Pasar 'true' como tercer parámetro si el golpe causó la muerte
            bool causedDeath = (currentHealth <= 0);
            playerScore.RegisterBulletHit(isHeadshot, hitPoint, causedDeath);
        }

        //Debug.Log($"💥 Impacto de bala: {(isHeadshot ? "HEADSHOT" : "BODYSHOT")} - Daño: {finalDamage} - Salud restante: {currentHealth}");

        // Verificar si murió
        if (currentHealth <= 0)
        {
            Die(isHeadshot, hitPoint);
        }
    }

    // Mantener métodos existentes por compatibilidad
    public void OnHit(Vector3 hitPoint, Collider hitCollider)
    {
        TakeBulletDamage(bodyDamage, hitPoint, hitCollider);
    }

    public void ProcessHit(RaycastHit hit)
    {
        if (isDead || !canTakeDamage) return;
        TakeBulletDamage(bodyDamage, hit.point, hit.collider);
    }

    bool IsHeadshot(Collider hitCollider)
    {
        if (hitCollider == headCollider) return true;
        if (hitCollider.CompareTag(headTag)) return true;
        if (hitCollider.name.ToLower().Contains("head")) return true;
        return false;
    }

    Collider FindHeadCollider()
    {
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            if (col.CompareTag(headTag) || col.name.ToLower().Contains("head"))
            {
                return col;
            }
        }
        return null;
    }

    void Die(bool wasHeadshot, Vector3 hitPoint)
    {
        isDead = true;

        if (enemyShooting != null)
            enemyShooting.enabled = false;

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }

        if (deathEffect != null)
        {
            GameObject effectInstance = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(effectInstance, 2f);
        }

        //Debug.Log("🎯 Enemigo eliminado: " + (wasHeadshot ? "HEADSHOT" : "Bodyshot"));
        Destroy(gameObject, 0.1f);
    }

    public void SetCanTakeDamage(bool canTakeDamage)
    {
        this.canTakeDamage = canTakeDamage;
        //Debug.Log("🎯 Enemigo puede recibir daño: " + canTakeDamage);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("KillemAll"))
        {
            //Debug.Log("💀 Enemigo colisionó con EnemyDeath, será destruido");
            Die(false, transform.position);
        }
    }

    // NUEVO: Para debug visual de la salud
    void OnGUI()
    {
        if (currentHealth < maxHealth)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);
            GUI.Label(new Rect(screenPos.x - 50, Screen.height - screenPos.y, 100, 20),
                     $"HP: {currentHealth}/{maxHealth}");
        }
    }
}