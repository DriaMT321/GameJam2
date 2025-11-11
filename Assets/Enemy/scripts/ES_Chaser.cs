using UnityEngine;
using System.Collections;

public class ES_Chaser : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 3f;
    public float skullRotationSpeed = 2f;
    public int damageAmount = 10;

    [Header("Tiempo de Activación")]
    public float activationDelay = 1f;

    [Header("Estados")]
    public bool isChasing = false;

    private Transform player;
    private PlayerHealth playerHealth;
    private Vector3 initialDirection;
    private AudioSource audioSource;
    private bool hasPlayedSound = false;
    [SerializeField] private Transform skullMesh;
    [SerializeField] private Transform skullChin;
    [SerializeField] private float rotationSpeed = 2f;

    private bool isOpening = false;
    private Light[] eyeLights;
    private Color originalLightColor = Color.white;
    private Color chaseLightColor = Color.red;

    [Header("Efectos")]
    public GameObject activationEffect;
    public GameObject skullCollisionEffect;

    void Start()
    {
        // Encontrar al jugador
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();

        // Configurar movimiento recto inicial (hacia adelante en Z)
        initialDirection = Vector3.forward;

        // Obtener AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("No se encontró AudioSource en el enemigo");
        }

        // Buscar los objetos hijos del mesh
        FindSkullParts();
        if (player == null)
        {
            Debug.LogError("No se encontró objeto con tag 'Player'");
        }

        FindEyesAndStoreOriginalColor();

        // Activar para recibir daño inmediatamente
        ES_Health enemyHealth = GetComponent<ES_Health>();
        if (enemyHealth != null)
        {
            enemyHealth.SetCanTakeDamage(true);
        }

        // Iniciar activación después del delay
        StartCoroutine(ActivateAfterDelay());
    }

    IEnumerator ActivateAfterDelay()
    {
        // Esperar el tiempo de activación
        yield return new WaitForSeconds(activationDelay);

        // Activar el modo persecución
        ActivateChaser();
    }

    void ActivateChaser()
    {
        isChasing = true;

        // Efectos de activación
        PlayChaseSound();
        RotateSkullMesh();
        ChangeEyeColor(chaseLightColor);

        // Efecto visual de activación
        if (activationEffect != null)
        {
            GameObject effect = Instantiate(activationEffect, transform.position, Quaternion.identity);
            Destroy(effect, 2f);
        }

        Debug.Log("🎯 ES_Chaser activado después de " + activationDelay + " segundos");
    }

    void FindSkullParts()
    {
        // Buscar el objeto hijo "skull" (prefab)
        Transform skullChild = transform.Find("skull");
        if (skullChild != null)
        {
            // Buscar los hijos dentro del skull
            foreach (Transform child in skullChild)
            {
                if (child.CompareTag("Skull"))
                {
                    skullMesh = child;
                }
                else if (child.CompareTag("Skull_Chin"))
                {
                    skullChin = child;
                }
            }
        }

        if (skullMesh == null) Debug.LogWarning("No se encontró objeto con tag 'Skull'");
        if (skullChin == null) Debug.LogWarning("No se encontró objeto con tag 'Skull_Chin'");
    }

    void Update()
    {
        if (!isChasing)
        {
            // Movimiento recto hasta activarse
            MoveStraight();
        }
        else
        {
            // Perseguir al jugador
            ChasePlayer();
        }

        if (isOpening)
        {
            if (skullMesh != null)
            {
                // Rotar el cráneo hacia +25°
                Quaternion targetRotMesh = Quaternion.Euler(-25f, 0, 0);
                skullMesh.localRotation = Quaternion.Lerp(
                    skullMesh.localRotation,
                    targetRotMesh,
                    Time.deltaTime * skullRotationSpeed
                );
            }

            if (skullChin != null)
            {
                // Rotar la quijada hacia -25°
                Quaternion targetRotChin = Quaternion.Euler(25f, 0, 0);
                skullChin.localRotation = Quaternion.Lerp(
                    skullChin.localRotation,
                    targetRotChin,
                    Time.deltaTime * skullRotationSpeed
                );
            }
        }
    }

    void MoveStraight()
    {
        // Moverse recto hacia adelante en el eje Z
        transform.Translate(initialDirection * moveSpeed * Time.deltaTime, Space.World);
    }

    void ChasePlayer()
    {
        if (player == null) return;

        // Calcular dirección hacia el jugador
        Vector3 direction = (player.position - transform.position).normalized;

        // Rotar hacia el jugador
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(-direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }

        // Moverse hacia el jugador (en coordenadas mundiales)
        transform.position += direction * -moveSpeed * Time.deltaTime;
    }

    void PlayChaseSound()
    {
        if (audioSource != null && !hasPlayedSound)
        {
            audioSource.Play();
            hasPlayedSound = true;
        }
    }

    public void RotateSkullMesh()
    {
        // Antes de iniciar la apertura, aseguramos que empiece cerrado
        if (skullMesh != null) skullMesh.localRotation = Quaternion.identity;
        if (skullChin != null) skullChin.localRotation = Quaternion.identity;

        isOpening = true;
    }

    void OnTriggerEnter(Collider other)
    {
        // Verificar si chocó con el jugador (funciona en ambos modos)
        if (other.CompareTag("Player"))
        {
            AttackPlayer();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // También verificar colisión con el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            AttackPlayer();
        }
    }

    void AttackPlayer()
    {
        if (playerHealth != null)
        {
            // Aplicar daño al jugador
            playerHealth.TakeDamage(damageAmount);

            // Instanciar el efecto de colisión
            if (skullCollisionEffect != null)
            {
                GameObject effectInstance = Instantiate(skullCollisionEffect, transform.position, Quaternion.identity);
                Destroy(effectInstance, 2f);
            }

            // Destruir el enemigo tras un pequeño delay
            Destroy(gameObject, 0.1f);
        }
    }

    // Visualizar estado en el editor
    void OnDrawGizmos()
    {
        if (isChasing)
        {
            Gizmos.color = Color.red;
            if (player != null)
            {
                Gizmos.DrawLine(transform.position, player.position);
            }
        }
        else
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, transform.forward * 2f);
        }
    }

    void FindEyesAndStoreOriginalColor()
    {
        GameObject[] eyeObjects = GameObject.FindGameObjectsWithTag("Skull_Eye");
        eyeLights = new Light[eyeObjects.Length];

        for (int i = 0; i < eyeObjects.Length; i++)
        {
            eyeLights[i] = eyeObjects[i].GetComponent<Light>();
            if (eyeLights[i] != null)
            {
                originalLightColor = eyeLights[i].color;
            }
        }
    }

    void ChangeEyeColor(Color newColor)
    {
        if (eyeLights != null)
        {
            foreach (Light eyeLight in eyeLights)
            {
                if (eyeLight != null)
                {
                    eyeLight.color = newColor;
                }
            }
        }
    }
}