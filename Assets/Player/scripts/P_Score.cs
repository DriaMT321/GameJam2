using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerScoreSystem : MonoBehaviour
{
    [Header("Configuración de Puntos")]
    public int headshotPoints = 1000;
    public int bodyshotPoints = 5000;
    public int killBonus = 2000; // Puntos extra por eliminar enemigo

    [Header("UI References")]
    public TextMeshPro scoreText;           // UI dentro del nivel
    public TextMeshPro scoreTextUI;     // UI final (pantalla de resultados)
    public TextMeshPro pointsPopupText;
    public TextMeshPro highScoreTextUI; // UI para mostrar el récord al final
    public GameObject headshotEffect;       // Efecto visual para headshot

    // Puntos actuales y récord
    private int currentScore = 0;
    private int highScore = 0;

    void Start()
    {
        // Bloquear cursor y ocultarlo (solo si se necesita en gameplay)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Cargar récord guardado
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        UpdateScoreUI();

        // Intentar encontrar referencias si no están asignadas
        if (scoreText == null)
        {
            scoreText = GameObject.Find("ScoreText")?.GetComponent<TextMeshPro>();
        }
    }

    // MÉTODO ACTUALIZADO - Para el nuevo sistema de balas
    public void AddPoints(bool isHeadshot, Vector3 hitPosition, bool isKill = false)
    {
        int pointsToAdd = isHeadshot ? headshotPoints : bodyshotPoints;

        // Bonus por eliminar enemigo
        if (isKill)
        {
            pointsToAdd += killBonus;
        }

        currentScore += pointsToAdd;

        // Verificar si hay nuevo récord
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        // Actualizar UI
        UpdateScoreUI();

        // Mostrar popup
        ShowPointsPopup(pointsToAdd, hitPosition, isHeadshot, isKill);

        // Efecto visual
        if (isHeadshot && headshotEffect != null)
        {
            Instantiate(headshotEffect, hitPosition, Quaternion.identity);
        }

        string logMessage = (isHeadshot ? "HEADSHOT! " : "Bodyshot: ") +
                           pointsToAdd + " puntos! Total: " + currentScore;
        if (isKill) logMessage += " + KILL BONUS!";

        Debug.Log(logMessage);
    }

    // MÉTODO COMPATIBLE CON EL SISTEMA ANTERIOR (para no romper código existente)
    public void AddPoints(bool isHeadshot, Vector3 hitPosition)
    {
        AddPoints(isHeadshot, hitPosition, false);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + currentScore.ToString();

        if (scoreTextUI != null)
            scoreTextUI.text = "Score: " + currentScore.ToString();

        if (highScoreTextUI != null)
            highScoreTextUI.text = "High Score: " + highScore.ToString();
    }

    void ShowPointsPopup(int points, Vector3 worldPosition, bool isHeadshot, bool isKill)
    {
        if (pointsPopupText != null)
        {
            TextMeshPro popup = Instantiate(pointsPopupText,
                worldPosition + Vector3.up * 2f, // Un poco más arriba del impacto
                Quaternion.identity);

            string popupText = "";

            if (isHeadshot)
                popupText += "HEADSHOT!\n";

            popupText += "+" + points;

            if (isKill)
                popupText += "\nKILL BONUS!";

            popup.text = popupText;

            // Colores diferentes según el tipo de impacto
            if (isHeadshot && isKill)
                popup.color = Color.red; // Headshot kill = rojo
            else if (isHeadshot)
                popup.color = Color.yellow; // Headshot normal = amarillo
            else if (isKill)
                popup.color = Color.green; // Kill normal = verde
            else
                popup.color = Color.white; // Impacto normal = blanco

            // Añadir un pequeño movimiento hacia arriba
            StartCoroutine(MovePopup(popup.gameObject));

            Destroy(popup.gameObject, 2f);
        }
    }

    // Corrutina para animar el popup
    private System.Collections.IEnumerator MovePopup(GameObject popup)
    {
        float duration = 1.5f;
        float elapsed = 0f;
        Vector3 startPos = popup.transform.position;
        Vector3 endPos = startPos + Vector3.up * 3f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (popup != null)
            {
                popup.transform.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
            }
            yield return null;
        }
    }

    // MÉTODO ESPECÍFICO PARA EL NUEVO SISTEMA DE BALAS
    public void RegisterBulletHit(bool isHeadshot, Vector3 hitPosition, bool causedDeath)
    {
        AddPoints(isHeadshot, hitPosition, causedDeath);
    }

    // 🔹 Devuelve la puntuación actual
    public int GetCurrentScore()
    {
        return currentScore;
    }

    // 🔹 Devuelve el récord guardado
    public int GetHighScore()
    {
        return highScore;
    }

    // 🔹 Resetea solo la puntuación actual
    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    // 🔹 Añadir puntos de bonificación
    public void AddBonusPoints(int bonusPoints)
    {
        currentScore += bonusPoints;
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        UpdateScoreUI();
    }

    // 🔹 Guardar todo al cerrar el juego
    void OnApplicationQuit()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }

    // 🔹 (Opcional) Reiniciar el récord manualmente
    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey("HighScore");
        highScore = 0;
        UpdateScoreUI();
    }
}