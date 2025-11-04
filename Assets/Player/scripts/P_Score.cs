using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerScoreSystem : MonoBehaviour
{
    [Header("Configuración de Puntos")]
    public int headshotPoints = 1000;
    public int bodyshotPoints = 5000;

    [Header("UI References")]
    public TextMeshPro scoreText;           // UI dentro del nivel
    public TextMeshProUGUI scoreTextUI;     // UI final (pantalla de resultados)
    public TextMeshPro pointsPopupText;
    public TextMeshProUGUI highScoreTextUI; // UI para mostrar el récord al final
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

    public void AddPoints(bool isHeadshot, Vector3 hitPosition)
    {
        int pointsToAdd = isHeadshot ? headshotPoints : bodyshotPoints;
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
        ShowPointsPopup(pointsToAdd, hitPosition, isHeadshot);

        // Efecto visual
        if (isHeadshot && headshotEffect != null)
        {
            Instantiate(headshotEffect, hitPosition, Quaternion.identity);
        }

        Debug.Log((isHeadshot ? "HEADSHOT! " : "Bodyshot: ") + pointsToAdd +
                  " puntos! Total: " + currentScore);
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

    void ShowPointsPopup(int points, Vector3 worldPosition, bool isHeadshot)
    {
        if (pointsPopupText != null)
        {
            TextMeshPro popup = Instantiate(pointsPopupText,
                worldPosition,
                Quaternion.identity);

            popup.text = (isHeadshot ? "HEADSHOT!\n" : "") + "+" + points;
            popup.color = isHeadshot ? Color.yellow : Color.white;

            Destroy(popup.gameObject, 2f);
        }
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
