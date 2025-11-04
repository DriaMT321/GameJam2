using UnityEngine;

public class ES_Chaser : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 3f;
    public float skullRotationSpeed = 2f;
    public int damageAmount = 10;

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

    private bool isOpening = false; private Light[] eyeLights;
    private Color originalLightColor = Color.white;
    private Color chaseLightColor = Color.red;

    [Header("Efectos")]
    public GameObject goalCollisionEffect;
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
            // Movimiento recto hasta chocar con goal
            MoveStraight();
        }
        else
        {
            // Perseguir al jugador
            ChasePlayer();

            // Reproducir sonido y rotar mesh cuando empieza a perseguir
            if (!hasPlayedSound)
            {
                PlayChaseSound();
                RotateSkullMesh();
                ChangeEyeColor(chaseLightColor);
                hasPlayedSound = true;
            }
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
        //Debug.Log("Persiguiendo al jugador");
    }

    void PlayChaseSound()
    {
        if (audioSource != null)
        {
            audioSource.Play();
            //Debug.Log("Reproduciendo sonido de persecución");
        }
    }

    public void RotateSkullMesh()
    {
        // Antes de iniciar la apertura, aseguramos que empiece cerrado
        if (skullMesh != null) skullMesh.localRotation = Quaternion.identity;
        if (skullChin != null) skullChin.localRotation = Quaternion.identity;

        isOpening = true;

        //Debug.Log("Abriendo la boca del cráneo");
    }
    void OnTriggerEnter(Collider other)
    {
        // Verificar si chocó con el objeto goal
        if (other.CompareTag("Goal"))
        {
            //Debug.Log("Enemigo activado - comenzando persecución");
            isChasing = true;

            // Activar que pueda recibir daño
            ES_Health enemyHealth = GetComponent<ES_Health>();
            if (enemyHealth != null)
            {
                enemyHealth.SetCanTakeDamage(true);
            }
            else
            {
                Debug.LogError("No se encontró E_Health en el enemigo");
            }

            // Aplicar efecto al chocar con el goal
            ApplyGoalCollisionEffect(other.ClosestPoint(transform.position));
        }

        // Verificar si chocó con el jugador
        if (other.CompareTag("Player") && isChasing)
        {
            //Debug.Log("Enemigo colisionó con el jugador");
            AttackPlayer();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // También verificar colisión con el jugador
        if (collision.gameObject.CompareTag("Player") && isChasing)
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

    // Añade este método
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

    void ApplyGoalCollisionEffect(Vector3 collisionPoint)
    {
        // Efecto visual
        if (goalCollisionEffect != null)
        {
            GameObject effect = Instantiate(goalCollisionEffect, collisionPoint, Quaternion.identity);
            Destroy(effect, 2f); // Destruir después de 2 segundos
        }

        //Debug.Log("Efecto de colisión con Goal activado");
    }
}