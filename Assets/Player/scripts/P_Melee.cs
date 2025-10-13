using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [Header("Configuración del Ataque")]
    public float attackRange = 2f;
    public float attackAngle = 90f;
    public float attackCooldown = 1f;

    [Header("Referencias")]
    public Transform attackPoint;
    public GameObject slashEffectPrefab;
    public AudioClip slashSound;

    [Header("Timing")]
    public float effectDelay = 0.1f;
    public float effectDuration = 0.5f;

    // Variables internas
    private bool canAttack = true;
    private float cooldownTimer = 0f;
    private Camera playerCamera;
    private AudioSource audioSource;

    void Start()
    {
        playerCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();

        if (attackPoint == null)
            attackPoint = transform;

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        UpdateCooldown();
        HandleInput();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.E) && canAttack)
        {
            PerformMeleeAttack();
        }
    }

    void UpdateCooldown()
    {
        if (!canAttack)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                canAttack = true;
            }
        }
    }

    public void PerformMeleeAttack()
    {
        if (!canAttack) return;

        // Iniciar cooldown
        canAttack = false;
        cooldownTimer = attackCooldown;

        // Sonido
        if (slashSound != null)
            audioSource.PlayOneShot(slashSound);

        // Efecto visual con delay para sincronizar
        Invoke("CreateSlashEffect", effectDelay);

        // Detección de golpe a enemigos
        DetectEnemies();

        Debug.Log("Ataque melee realizado!");
    }

    void CreateSlashEffect()
    {
        if (slashEffectPrefab != null)
        {
            Vector3 spawnPosition = attackPoint.position;
            Quaternion spawnRotation = attackPoint.rotation;

            // Ajustar rotación basada en la cámara
            if (playerCamera != null)
            {
                spawnRotation = playerCamera.transform.rotation;
            }

            GameObject slashEffect = Instantiate(slashEffectPrefab, spawnPosition, spawnRotation);

            // Destruir el efecto después de un tiempo
            Destroy(slashEffect, effectDuration);
        }
    }

    void DetectEnemies()
    {
        Vector3 attackOrigin = attackPoint.position;
        Vector3 attackDirection = attackPoint.forward;

        if (playerCamera != null)
        {
            attackDirection = playerCamera.transform.forward;
        }

        // Detección por sphere cast para área cónica
        RaycastHit[] hits = Physics.SphereCastAll(attackOrigin, attackRange * 0.5f, attackDirection, attackRange);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider != null && hit.collider.gameObject != gameObject)
            {
                // Verificar si está dentro del ángulo de ataque
                Vector3 directionToTarget = (hit.point - attackOrigin).normalized;
                float angleToTarget = Vector3.Angle(attackDirection, directionToTarget);

                if (angleToTarget <= attackAngle * 0.5f)
                {
                    ProcessEnemyHit(hit);
                }
            }
        }
    }

    void ProcessEnemyHit(RaycastHit hit)
    {
        Debug.Log("Melee hit: " + hit.collider.name);

        // Buscar componente Enemy en el objeto golpeado o en sus padres
        Enemy enemy = hit.collider.GetComponent<Enemy>();
        if (enemy == null)
        {
            enemy = hit.collider.GetComponentInParent<Enemy>();
        }

        // Si es un enemigo, eliminarlo
        if (enemy != null)
        {
            enemy.OnHit(hit.point, hit.collider);
        }
    }

    // Método para forzar el ataque (útil para pruebas)
    public void ForceMeleeAttack()
    {
        PerformMeleeAttack();
    }

    // Métodos públicos para consultar estado
    public bool CanMeleeAttack()
    {
        return canAttack;
    }

    public float GetCooldownPercentage()
    {
        return 1f - (cooldownTimer / attackCooldown);
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            // Dibujar área de ataque
            Gizmos.color = Color.red;
            Vector3 attackDirection = attackPoint.forward;

            if (playerCamera != null)
            {
                attackDirection = playerCamera.transform.forward;
            }

            // Cono de ataque
            Vector3 leftBoundary = Quaternion.Euler(0, -attackAngle * 0.5f, 0) * attackDirection * attackRange;
            Vector3 rightBoundary = Quaternion.Euler(0, attackAngle * 0.5f, 0) * attackDirection * attackRange;

            Gizmos.DrawRay(attackPoint.position, attackDirection * attackRange);
            Gizmos.DrawRay(attackPoint.position, leftBoundary);
            Gizmos.DrawRay(attackPoint.position, rightBoundary);
            Gizmos.DrawWireSphere(attackPoint.position + attackDirection * attackRange, attackRange * 0.3f);
        }
    }
}