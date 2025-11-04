using UnityEngine;

public class ES_Health : MonoBehaviour, IEnemyHealth
{
    [Header("Componentes del Enemigo")]
    public string headTag = "Head";
    public string bodyTag = "Body";
    public GameObject deathEffect;

    [Header("Sonidos")]
    public AudioClip deathSound;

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

    public void OnHit(Vector3 hitPoint, Collider hitCollider)
    {
        if (isDead || !canTakeDamage) return;

        bool isHeadshot = IsHeadshot(hitCollider);

        if (playerScore != null)
        {
            playerScore.AddPoints(isHeadshot, hitPoint);
        }

        Die(isHeadshot, hitPoint);
    }

    public void ProcessHit(RaycastHit hit)
    {
        if (isDead || !canTakeDamage) return;
        OnHit(hit.point, hit.collider);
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

        //Debug.Log("Enemigo eliminado: " + (wasHeadshot ? "HEADSHOT" : "Bodyshot"));
        Destroy(gameObject, 0.1f);
    }

    public void SetCanTakeDamage(bool canTakeDamage)
    {
        this.canTakeDamage = canTakeDamage;
        //Debug.Log("Enemigo puede recibir daño: " + canTakeDamage);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("KillemAll"))
        {
            Debug.Log("Enemigo colisionó con EnemyDeath, será destruido");
            Die(false, transform.position);
        }
    }
}