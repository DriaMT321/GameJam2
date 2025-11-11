using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class TxtFadeIn : MonoBehaviour
{
    [Header("Configuración Fade In")]
    public float fadeDuration = 2.0f; // Duración del fade in en segundos
    public float startDelay = 1.0f; // Tiempo antes de empezar el fade in
    public bool disableAfterFade = false; // Si desactivar el texto después del fade

    private TextMeshProUGUI creditsText;
    private Image creditsImage;

    void Start()
    {
        // Intentar obtener TextMeshProUGUI primero
        creditsText = GetComponent<TextMeshProUGUI>();

        if (creditsText != null)
        {
            // Iniciar transparente
            SetAlpha(0f);

            // Iniciar el fade in después del delay
            StartCoroutine(FadeInCoroutine());
        }
        else
        {
            Debug.LogError("No se encontró componente TextMeshProUGUI o Image en el objeto");
        }
    }

    IEnumerator FadeInCoroutine()
    {
        // Esperar el delay inicial
        yield return new WaitForSeconds(startDelay);

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            SetAlpha(alpha);
            yield return null;
        }

        // Asegurarse de que quede completamente visible
        SetAlpha(1f);

        // Opcional: desactivar después de un tiempo
        if (disableAfterFade)
        {
            yield return new WaitForSeconds(2f); // Esperar 2 segundos adicionales
            gameObject.SetActive(false);
        }

        Debug.Log("Fade in de créditos completado");
    }

    void SetAlpha(float alpha)
    {
        if (creditsText != null)
        {
            Color color = creditsText.color;
            creditsText.color = new Color(color.r, color.g, color.b, alpha);
        }
        else if (creditsImage != null)
        {
            Color color = creditsImage.color;
            creditsImage.color = new Color(color.r, color.g, color.b, alpha);
        }
    }

    // Método público para iniciar el fade in manualmente
    public void StartFadeIn()
    {
        if (creditsText != null || creditsImage != null)
        {
            StartCoroutine(FadeInCoroutine());
        }
    }

    // Método público para resetear a transparente
    public void ResetToTransparent()
    {
        SetAlpha(0f);
    }
}