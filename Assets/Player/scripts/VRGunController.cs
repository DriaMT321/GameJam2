using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Pega este script en CADA pistola
public class VRGunController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform firePoint;
    public PlayerShooting playerShooting;
    public AudioClip shootSound;

    private XRGrabInteractable grabInteractable;
    private AudioSource audioSource;
    private bool isShooting = false;

    void Start()
    {
        // Configurar componentes de XR
        SetupXRComponents();

        // Configurar audio
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
        }

        // Conectar al sistema de disparo
        if (playerShooting == null)
        {
            playerShooting = FindAnyObjectByType<PlayerShooting>();
        }
    }

    void SetupXRComponents()
    {
        // Asegurarse de tener XRGrabInteractable
        grabInteractable = GetComponent<XRGrabInteractable>();
        if (grabInteractable == null)
        {
            grabInteractable = gameObject.AddComponent<XRGrabInteractable>();
        }

        // Configurar el grab interactable
        grabInteractable.throwOnDetach = false;
        grabInteractable.trackPosition = true;
        grabInteractable.trackRotation = true;

        // Configurar eventos
        grabInteractable.activated.AddListener(OnShootPressed);
        grabInteractable.deactivated.AddListener(OnShootReleased);

        // Asegurarse de tener Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.useGravity = false;

        // Asegurarse de tener Collider
        Collider collider = GetComponent<Collider>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<BoxCollider>();
        }
        collider.isTrigger = true;
    }

    void Update()
    {
        // Disparo continuo mientras se mantiene el trigger
        if (isShooting && playerShooting != null && firePoint != null)
        {
            Shoot();
        }
    }

    void OnShootPressed(ActivateEventArgs args)
    {
        isShooting = true;
        Debug.Log($"Disparando con: {gameObject.name}");
    }

    void OnShootReleased(DeactivateEventArgs args)
    {
        isShooting = false;
    }

    void Shoot()
    {
        if (playerShooting != null && firePoint != null)
        {
            playerShooting.ShootFromPosition(firePoint.position, firePoint.forward);

            // Efectos de sonido
            if (shootSound != null && audioSource != null && !audioSource.isPlaying)
            {
                audioSource.PlayOneShot(shootSound);
            }
        }
    }

    public void SetPlayerShooting(PlayerShooting shootingSystem)
    {
        playerShooting = shootingSystem;
        Debug.Log($"PlayerShooting conectado a: {gameObject.name}");
    }

    void OnDestroy()
    {
        // Limpiar eventos
        if (grabInteractable != null)
        {
            grabInteractable.activated.RemoveListener(OnShootPressed);
            grabInteractable.deactivated.RemoveListener(OnShootReleased);
        }
    }
}