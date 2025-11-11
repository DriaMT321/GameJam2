using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class CreditsFadeIn : MonoBehaviour
{
    [Header("Configuración Fade")]
    public float fadeInDuration = 2.0f; // Duración del fade in
    public float fadeOutDuration = 2.0f; // Duración del fade out
    public float startDelay = 1.0f; // Tiempo antes de empezar el fade in
    public float displayDuration = 3.0f; // Tiempo que se muestra antes del fade out
    public bool disableAfterFade = true; // Si desactivar el texto después del fade out

    private TextMeshProUGUI creditsText;
    private Image creditsImage;

    void Start()
    {
        // Intentar obtener TextMeshProUGUI primero
        creditsText = GetComponent<TextMeshProUGUI>();

        // Si no hay TextMeshPro, intentar obtener Image
        if (creditsText == null)
        {
            creditsImage = GetComponent<Image>();
        }

        if (creditsText != null || creditsImage != null)
        {
            // Iniciar transparente
            SetAlpha(0f);

            // Iniciar la secuencia completa
            StartCoroutine(CompleteFadeSequence());
        }
        else
        {
            Debug.LogError("No se encontró componente TextMeshProUGUI o Image en el objeto");
        }
    }

    IEnumerator CompleteFadeSequence()
    {
        // Esperar el delay inicial
        yield return new WaitForSeconds(startDelay);

        // FADE IN
        float elapsedTime = 0f;
        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeInDuration);
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(1f);
        Debug.Log("Fade in de créditos completado");

        // MANTENER VISIBLE
        yield return new WaitForSeconds(displayDuration);

        // FADE OUT
        elapsedTime = 0f;
        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutDuration);
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(0f);
        Debug.Log("Fade out de créditos completado");

        // Desactivar si está configurado
        if (disableAfterFade)
        {
            gameObject.SetActive(false);
        }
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

    // Método público para iniciar la secuencia manualmente
    public void StartFadeSequence()
    {
        if (creditsText != null || creditsImage != null)
        {
            StartCoroutine(CompleteFadeSequence());
        }
    }

    // Método público para solo fade in
    public void StartFadeIn()
    {
        StartCoroutine(FadeInOnly());
    }

    // Método público para solo fade out
    public void StartFadeOut()
    {
        StartCoroutine(FadeOutOnly());
    }

    IEnumerator FadeInOnly()
    {
        float elapsedTime = 0f;
        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeInDuration);
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(1f);
    }

    IEnumerator FadeOutOnly()
    {
        float elapsedTime = 0f;
        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutDuration);
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(0f);

        if (disableAfterFade)
        {
            gameObject.SetActive(false);
        }
    }

    // Método público para resetear a transparente
    public void ResetToTransparent()
    {
        SetAlpha(0f);
    }
}