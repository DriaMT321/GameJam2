using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BlackScreenFade : MonoBehaviour
{
    [Header("Configuración Fade")]
    public float fadeDuration = 2.0f; // Duración del fade en segundos
    public float startDelay = 1.0f; // Tiempo antes de empezar el fade

    private Image blackScreen;
    private Color originalColor;

    void Start()
    {
        // Obtener el componente Image
        blackScreen = GetComponent<Image>();

        if (blackScreen != null)
        {
            // Guardar el color original (completamente negro)
            originalColor = blackScreen.color;

            // Iniciar el fade después del delay
            StartCoroutine(FadeOutCoroutine());
        }
        else
        {
            Debug.LogError("No se encontró componente Image en el objeto");
        }
    }

    IEnumerator FadeOutCoroutine()
    {
        // Esperar el delay inicial
        yield return new WaitForSeconds(startDelay);

        float elapsedTime = 0f;
        Color startColor = originalColor;
        Color targetColor = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            blackScreen.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        // Asegurarse de que quede completamente transparente
        blackScreen.color = targetColor;

        // Opcional: desactivar el GameObject después del fade
        // gameObject.SetActive(false);

        Debug.Log("Fade completado");
    }

    // Método público para iniciar el fade manualmente si es necesario
    public void StartFade()
    {
        if (blackScreen != null)
        {
            StartCoroutine(FadeOutCoroutine());
        }
    }
}