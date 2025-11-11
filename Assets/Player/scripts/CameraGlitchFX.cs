using UnityEngine;
using System.Collections;

public class CameraGlitchEffect : MonoBehaviour
{
    [Header("Configuración del Glitch")]
    public float shakeIntensity = 0.1f;
    public float shakeDuration = 0.2f;
    public Color damageColor = new Color(1f, 0.5f, 0.5f, 1f);

    private Camera mainCamera;
    private Vector3 originalPosition;
    private Color originalBackgroundColor;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        if (mainCamera != null)
        {
            originalPosition = mainCamera.transform.localPosition;
            originalBackgroundColor = mainCamera.backgroundColor;
        }
        else
        {
            Debug.LogError("No se encontró componente Camera");
        }
    }

    public void TriggerGlitchEffect()
    {
        if (mainCamera != null)
        {
            StartCoroutine(GlitchCoroutine());
        }
    }

    private IEnumerator GlitchCoroutine()
    {
        float elapsedTime = 0f;
        Vector3 originalCamPos = mainCamera.transform.localPosition;

        while (elapsedTime < shakeDuration)
        {
            elapsedTime += Time.deltaTime;

            // Camera shake
            float shakeX = Random.Range(-shakeIntensity, shakeIntensity);
            float shakeY = Random.Range(-shakeIntensity, shakeIntensity);
            mainCamera.transform.localPosition = originalCamPos + new Vector3(shakeX, shakeY, 0f);

            // Color tint (rojo temporal)
            if (elapsedTime < shakeDuration * 0.3f)
            {
                mainCamera.backgroundColor = Color.Lerp(originalBackgroundColor, damageColor,
                    Mathf.PingPong(elapsedTime * 10f, 1f));
            }

            yield return null;
        }

        // Restaurar posición y color original
        mainCamera.transform.localPosition = originalCamPos;
        mainCamera.backgroundColor = originalBackgroundColor;
    }
}