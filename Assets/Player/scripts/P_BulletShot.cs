using UnityEngine;
using UnityEngine.InputSystem;

public class VRGunInputSystem : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float bulletSpeed = 20f;
    public float fireRate = 0.2f;
    public AudioClip shootSound;

    [Header("Configuración Visual")]
    public ParticleSystem muzzleFlash;

    [Header("Input Actions")]
    public InputActionReference shootAction;

    private AudioSource audioSource;
    private PlayerHealth playerHealth;
    private float nextFireTime = 0f;
    private bool canShoot = true;
    private bool isPlayerAlive = true;

    void Start()
    {
        // Configurar AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
        }

        // Buscar el PlayerHealth
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogWarning("❌ No se encontró PlayerHealth en la escena");
        }

        // Configurar eventos del Input Action
        if (shootAction != null)
        {
            shootAction.action.started += OnShootPressed;
            shootAction.action.canceled += OnShootReleased;
            shootAction.action.Enable();
        }
        else
        {
            Debug.LogError("❌ Shoot Action no asignado en: " + gameObject.name);
        }
    }

    void Update()
    {
        // Verificar constantemente si el jugador está vivo
        if (playerHealth != null)
        {
            isPlayerAlive = playerHealth.IsAlive();

            // Deshabilitar el input action si el jugador está muerto
            if (!isPlayerAlive && shootAction != null && shootAction.action.enabled)
            {
                shootAction.action.Disable();
            }
            else if (isPlayerAlive && shootAction != null && !shootAction.action.enabled)
            {
                shootAction.action.Enable();
            }
        }
    }

    void OnShootPressed(InputAction.CallbackContext context)
    {
        // Verificar que el jugador esté vivo antes de disparar
        if (!isPlayerAlive) return;

        // Solo disparar si puede disparar y ha pasado el tiempo de fire rate
        if (canShoot && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
            canShoot = false;
        }
    }

    void OnShootReleased(InputAction.CallbackContext context)
    {
        // Permitir disparar nuevamente cuando se suelta el gatillo
        canShoot = true;
    }

    void Shoot()
    {
        // Doble verificación de que el jugador esté vivo
        if (!isPlayerAlive) return;

        if (firePoint == null)
        {
            Debug.LogError("❌ FirePoint no asignado en: " + gameObject.name);
            return;
        }

        if (bulletPrefab == null)
        {
            Debug.LogError("❌ BulletPrefab no asignado en: " + gameObject.name);
            return;
        }

        // Crear la bala
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Configurar física de la bala
        SetupBullet(bullet);

        // Efectos de sonido
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        // Efecto visual de muzzle flash
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }
    }

    void SetupBullet(GameObject bullet)
    {
        // Añadir o configurar Rigidbody
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb == null)
        {
            bulletRb = bullet.AddComponent<Rigidbody>();
        }

        bulletRb.linearVelocity = Vector3.zero;
        bulletRb.AddForce(firePoint.forward * bulletSpeed, ForceMode.VelocityChange);
        bulletRb.useGravity = false;

        // Añadir collider si no tiene
        if (bullet.GetComponent<Collider>() == null)
        {
            bullet.AddComponent<SphereCollider>();
        }

        Destroy(bullet, 3f);
    }

    void OnDestroy()
    {
        if (shootAction != null)
        {
            shootAction.action.started -= OnShootPressed;
            shootAction.action.canceled -= OnShootReleased;
        }
    }
}