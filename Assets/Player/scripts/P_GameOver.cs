using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class QuickGameOver : MonoBehaviour
{
    [Header("Referencias UI")]
    public TextMeshPro gameOverText;
    public TextMeshProUGUI scoreText;

    [Header("Configuración")]
    public float delayBeforeMenu = 3f; // Segundos antes de ir al menú

    private PlayerHealth playerHealth;
    private PlayerScoreSystem scoreSystem;
    private bool isGameOver = false;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        scoreSystem = FindAnyObjectByType<PlayerScoreSystem>();

        // Ocultar textos al inicio
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        if (scoreText != null) scoreText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Verificar si el jugador murió
        if (!isGameOver && playerHealth != null && !playerHealth.IsAlive())
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        isGameOver = true;

        // Mostrar textos
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "DESCONECTADO";
        }

        if (scoreText != null && scoreSystem != null)
        {
            scoreText.gameObject.SetActive(true);
            scoreText.text = $"PUNTUACIÓN: {scoreSystem.GetCurrentScore()}";
        }

        Debug.Log("Game Over - Volviendo al menú principal...");

        // Ir al menú después del delay
        Invoke("GoToMainMenu", delayBeforeMenu);
    }

    void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}