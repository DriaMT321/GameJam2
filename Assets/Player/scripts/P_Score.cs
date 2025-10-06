using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerScoreSystem : MonoBehaviour
{
    [Header("Configuración de Puntos")]
    public int headshotPoints = 1000;
    public int bodyshotPoints = 500;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI pointsPopupText;
    public GameObject headshotEffect; // Efecto visual para headshot

    // Puntos actuales del jugador
    private int currentScore = 0;

    void Start()
    {
        // Bloquear cursor
        Cursor.lockState = CursorLockMode.Locked;
        // Ocultar cursor
        Cursor.visible = false;

        UpdateScoreUI();

        // Si no hay referencias UI asignadas, intentar encontrarlas
        if (scoreText == null)
        {
            scoreText = GameObject.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();
        }
    }

    public void AddPoints(bool isHeadshot, Vector3 hitPosition)
    {
        int pointsToAdd = isHeadshot ? headshotPoints : bodyshotPoints;
        currentScore += pointsToAdd;

        // Actualizar UI
        UpdateScoreUI();

        // Mostrar popup de puntos
        ShowPointsPopup(pointsToAdd, hitPosition, isHeadshot);

        // Efecto especial para headshot
        if (isHeadshot && headshotEffect != null)
        {
            Instantiate(headshotEffect, hitPosition, Quaternion.identity);
        }

        Debug.Log((isHeadshot ? "HEADSHOT! " : "Bodyshot: ") + pointsToAdd + " puntos! Puntuación total: " + currentScore);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntos: " + currentScore.ToString();
        }
    }

    void ShowPointsPopup(int points, Vector3 worldPosition, bool isHeadshot)
    {
        if (pointsPopupText != null)
        {
            // Crear un texto flotante en la posición del impacto
            TextMeshProUGUI popup = Instantiate(pointsPopupText,
                worldPosition,
                Quaternion.identity);

            popup.text = (isHeadshot ? "HEADSHOT!\n" : "") + "+" + points;
            popup.color = isHeadshot ? Color.yellow : Color.white;

            // Destruir después de un tiempo
            Destroy(popup.gameObject, 2f);
        }
    }

    // Métodos públicos para acceder a los puntos
    public int GetCurrentScore()
    {
        return currentScore;
    }

    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    public void AddBonusPoints(int bonusPoints)
    {
        currentScore += bonusPoints;
        UpdateScoreUI();
    }
}