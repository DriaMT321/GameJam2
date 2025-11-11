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

    private float nextFireTime = 0f;
    private LineRenderer lineRenderer;
    private PlayerScoreSystem scoreSystem;

    void Start()
    {
        InitializeLineRenderer();

        // Buscar sistema de puntos
        scoreSystem = GetComponent<PlayerScoreSystem>();
        if (scoreSystem == null)
        {
            scoreSystem = FindAnyObjectByType<PlayerScoreSystem>();
        }

        // Buscar y conectar pistolas automáticamente
        FindAndConnectGuns();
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

    void FindAndConnectGuns()
    {
        // Buscar todas las pistolas en la escena
        VRGunController[] guns = FindObjectsByType<VRGunController>(FindObjectsSortMode.None);
        foreach (VRGunController gun in guns)
        {
            gun.SetPlayerShooting(this);
            Debug.Log($"Pistola conectada: {gun.gameObject.name}");
        }
    }

    // Método público para que las pistolas disparen
    public void ShootFromPosition(Vector3 position, Vector3 direction)
    {
        if (Time.time >= nextFireTime)
        {
            PerformRaycast(position, direction);
            nextFireTime = Time.time + fireRate;
        }
    }

    void PerformRaycast(Vector3 rayOrigin, Vector3 rayDirection)
    {
        RaycastHit[] hits = Physics.RaycastAll(rayOrigin, rayDirection, raycastDistance, targetLayers);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Goal")) continue;

            // Buscar cualquier enemigo que implemente IEnemyHealth
            IEnemyHealth enemy = hit.collider.GetComponent<IEnemyHealth>() ?? hit.collider.GetComponentInParent<IEnemyHealth>();
            if (enemy != null)
            {
                enemy.ProcessHit(hit);
                ShowRaycast(rayOrigin, hit.point);
                return;
            }
        }

        ShowRaycast(rayOrigin, rayOrigin + rayDirection * raycastDistance);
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

    void Update()
    {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            // Disparo de prueba desde la posición del jugador
            ShootFromPosition(transform.position + Vector3.up * 1.5f, transform.forward);
        }
    }

}