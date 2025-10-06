using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    public float raycastDistance = 50f;
    public int damage = 1;

    [Header("Configuración del Raycast Visual")]
    public Color enemyRayColor = Color.cyan;
    public float rayDuration = 0.2f;
    public float rayWidth = 0.03f;

    [Header("Timing")]
    public float shootDelay = 1f;
    public bool hasShot = false;

    [Header("Referencias")]
    public Transform shootPoint;
    public Transform player;

    private LineRenderer lineRenderer;
    private bool playerInSight = false;

    void Start()
    {
        InitializeLineRenderer();

        // Buscar al jugador automáticamente
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        // Si no hay punto de disparo asignado, usar este transform
        if (shootPoint == null)
            shootPoint = transform;
    }

    void Update()
    {
        if (!hasShot && player != null)
        {
            CheckPlayerInSight();
        }
    }

    void InitializeLineRenderer()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = enemyRayColor;
        lineRenderer.endColor = enemyRayColor;
        lineRenderer.startWidth = rayWidth;
        lineRenderer.endWidth = rayWidth;
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
    }

    void CheckPlayerInSight()
    {
        Vector3 directionToPlayer = (player.position - shootPoint.position).normalized;

        RaycastHit hit;
        bool canSeePlayer = Physics.Raycast(shootPoint.position, directionToPlayer, out hit, raycastDistance);

        if (canSeePlayer && hit.collider.CompareTag("Player"))
        {
            if (!playerInSight)
            {
                playerInSight = true;
                // Disparar después del delay
                Invoke("ShootAtPlayer", shootDelay);
            }
        }
        else
        {
            playerInSight = false;
        }
    }

    void ShootAtPlayer()
    {
        if (hasShot || player == null) return;

        Vector3 shootDirection = (player.position - shootPoint.position).normalized;

        RaycastHit hit;
        bool hitPlayer = Physics.Raycast(shootPoint.position, shootDirection, out hit, raycastDistance);

        // Mostrar el raycast visual
        ShowEnemyRaycast(shootPoint.position, hitPlayer ? hit.point : shootPoint.position + shootDirection * raycastDistance);

        if (hitPlayer && hit.collider.CompareTag("Player"))
        {
            // Aplicar daño al jugador
            PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Enemigo acertó al jugador!");
            }
        }

        hasShot = true;
        Debug.Log("Enemigo disparó (una vez)");
    }

    void ShowEnemyRaycast(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.enabled = true;
        Invoke("HideRaycast", rayDuration);
    }

    void HideRaycast()
    {
        lineRenderer.enabled = false;
    }

    // Método para resetear el disparo (útil si reciclas enemigos)
    public void ResetShooting()
    {
        hasShot = false;
        playerInSight = false;
    }

    // Método para disparar manualmente
    public void ForceShoot()
    {
        if (!hasShot)
        {
            ShootAtPlayer();
        }
    }

    void OnDrawGizmosSelected()
    {
        // Visualizar rango y dirección de disparo en el editor
        if (shootPoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(shootPoint.position, shootPoint.forward * raycastDistance);

            // Dibujar cono de visión
            Gizmos.color = Color.green;
            DrawVisionCone();
        }
    }

    void DrawVisionCone()
    {
        // Dibujar un cono simplificado para representar el campo de visión
        Vector3 forward = shootPoint.forward * raycastDistance;
        Vector3 left = Quaternion.Euler(0, -30, 0) * forward;
        Vector3 right = Quaternion.Euler(0, 30, 0) * forward;

        Gizmos.DrawRay(shootPoint.position, forward);
        Gizmos.DrawRay(shootPoint.position, left);
        Gizmos.DrawRay(shootPoint.position, right);
        Gizmos.DrawLine(shootPoint.position + left, shootPoint.position + right);
    }
}