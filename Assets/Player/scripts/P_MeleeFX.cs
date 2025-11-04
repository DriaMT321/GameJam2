using UnityEngine;

public class SlashEffect : MonoBehaviour
{
    [Header("Configuración del Efecto")]
    public float animationSpeed = 2f;
    public Vector3 startScale = new Vector3(0.1f, 0.1f, 0.1f);
    public Vector3 endScale = new Vector3(2f, 2f, 1f);
    public bool fadeOut = true;

    // Variables internas
    private float timer = 0f;
    private Renderer slashRenderer;
    private Material slashMaterial;

    void Start()
    {
        slashRenderer = GetComponent<Renderer>();
        if (slashRenderer != null)
        {
            slashMaterial = slashRenderer.material;
        }

        // Inicializar escala
        transform.localScale = startScale;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Animación de escala
        float progress = timer * animationSpeed;
        transform.localScale = Vector3.Lerp(startScale, endScale, progress);

        // Fade out al final
        if (fadeOut && slashMaterial != null && progress > 0.7f)
        {
            float alpha = Mathf.Lerp(1f, 0f, (progress - 0.7f) / 0.3f);
            Color color = slashMaterial.color;
            color.a = alpha;
            slashMaterial.color = color;
        }

        // Rotación para efecto de "corte"
        transform.Rotate(0, 0, 180 * Time.deltaTime);
    }

    // Método para configurar el color del efecto
    public void SetColor(Color newColor)
    {
        if (slashMaterial != null)
        {
            slashMaterial.color = newColor;
        }
    }
}