using UnityEngine;
using TMPro;

public class FadeOutTMP : MonoBehaviour
{
    public TextMeshPro textMeshPro;  // Arrastra el objeto TMP aquí
    public float fadeDuration = 2f;  // Tiempo total del fade

    private Color originalColor;
    private float timer = 0f;

    void Start()
    {
        if (textMeshPro == null)
            textMeshPro = GetComponent<TextMeshPro>();

        originalColor = textMeshPro.color;
    }

    void Update()
    {
        if (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);

            Color newColor = originalColor;
            newColor.a = alpha;
            textMeshPro.color = newColor;
        }
    }
}
