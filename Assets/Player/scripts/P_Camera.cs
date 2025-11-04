using UnityEngine;

public class LimitedCameraController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;
    public Transform cameraPivot;

    [Header("Configuración de Rotación")]
    public float rotationSpeed = 2f;
    public float minVerticalAngle = -30f; // Límite hacia abajo
    public float maxVerticalAngle = 30f;  // Límite hacia arriba
    public float minHorizontalAngle = -45f; // Límite izquierda
    public float maxHorizontalAngle = 45f;  // Límite derecha

    [Header("Configuración de Cámara")]
    public Vector3 cameraOffset = new Vector3(0f, 1.5f, -3f);
    public float followSpeed = 5f;

    // Variables internas
    private float currentVerticalRotation = 0f;
    private float currentHorizontalRotation = 0f;
    private Vector3 targetPosition;

    void Start()
    {
        // Si no hay pivot asignado, usar este transform
        if (cameraPivot == null)
            cameraPivot = transform;

        // Inicializar rotaciones
        currentVerticalRotation = 0f;
        currentHorizontalRotation = 0f;

        // Posicionar cámara correctamente al inicio
        UpdateCameraPosition();
    }

    void LateUpdate()
    {
        HandleCameraRotation();
        UpdateCameraPosition();
    }

    void HandleCameraRotation()
    {
        // Obtener input del mouse
        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

        // Aplicar rotación horizontal con límites
        currentHorizontalRotation += mouseX;
        currentHorizontalRotation = Mathf.Clamp(currentHorizontalRotation, minHorizontalAngle, maxHorizontalAngle);

        // Aplicar rotación vertical con límites
        currentVerticalRotation -= mouseY; // Invertir para controls naturales
        currentVerticalRotation = Mathf.Clamp(currentVerticalRotation, minVerticalAngle, maxVerticalAngle);

        // Aplicar rotación al pivot
        cameraPivot.localRotation = Quaternion.Euler(currentVerticalRotation, currentHorizontalRotation, 0f);
    }

    void UpdateCameraPosition()
    {
        if (player != null)
        {
            // Seguir al jugador suavemente
            targetPosition = player.position + cameraOffset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

            // La rotación ya está manejada por el pivot
        }
    }

    // Método para resetear la cámara a posición frontal
    public void ResetCamera()
    {
        currentVerticalRotation = 0f;
        currentHorizontalRotation = 0f;
    }

    // Métodos para ajustar límites en tiempo de ejecución
    public void SetVerticalLimits(float min, float max)
    {
        minVerticalAngle = min;
        maxVerticalAngle = max;
        currentVerticalRotation = Mathf.Clamp(currentVerticalRotation, min, max);
    }

    public void SetHorizontalLimits(float min, float max)
    {
        minHorizontalAngle = min;
        maxHorizontalAngle = max;
        currentHorizontalRotation = Mathf.Clamp(currentHorizontalRotation, min, max);
    }
}