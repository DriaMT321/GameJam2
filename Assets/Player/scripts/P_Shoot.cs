using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    public float fireRate = 0.2f;
    public float raycastDistance = 100f;
    public LayerMask targetLayers = -1;

    [Header("Configuración del Raycast Visual")]
    public Color rayColor = Color.red;
    public float rayDuration = 0.1f;
    public float rayWidth = 0.05f;

    [Header("Referencias")]
    public Transform firePoint;
    public Camera playerCamera;

    private float nextFireTime = 0f;
    private LineRenderer lineRenderer;
    private PlayerScoreSystem scoreSystem;

    void Start()
    {
        InitializeLineRenderer();

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (firePoint == null)
            firePoint = transform;

        // Buscar el sistema de puntos
        scoreSystem = GetComponent<PlayerScoreSystem>();
        if (scoreSystem == null)
            scoreSystem = FindAnyObjectByType<PlayerScoreSystem>();
    }

    void Update()
    {
        HandleShooting();
    }

    void InitializeLineRenderer()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = rayColor;
        lineRenderer.endColor = rayColor;
        lineRenderer.startWidth = rayWidth;
        lineRenderer.endWidth = rayWidth;
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
    }

    void HandleShooting()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Vector3 rayOrigin = firePoint.position;
        Vector3 rayDirection = firePoint.forward;

        if (playerCamera != null)
        {
            rayOrigin = playerCamera.transform.position;
            rayDirection = playerCamera.transform.forward;
        }

        RaycastHit hit;
        bool hasHit = Physics.Raycast(rayOrigin, rayDirection, out hit, raycastDistance, targetLayers);

        ShowRaycast(rayOrigin, hasHit ? hit.point : rayOrigin + rayDirection * raycastDistance);

        if (hasHit)
        {
            ProcessHit(hit);
        }
    }

    void ProcessHit(RaycastHit hit)
    {
        // Verificar si golpeamos un enemigo
        Enemy enemy = hit.collider.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.ProcessHit(hit);
            return;
        }

        // Si el enemigo está en un objeto padre
        Enemy parentEnemy = hit.collider.GetComponentInParent<Enemy>();
        if (parentEnemy != null)
        {
            parentEnemy.ProcessHit(hit);
            return;
        }

        Debug.Log("Impacto en: " + hit.collider.name);
    }

    void ShowRaycast(Vector3 start, Vector3 end)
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
}