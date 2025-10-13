using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int maxHealth = 3;
    public float invincibilityTime = 1f;

    [Header("UI References")]
    public TextMeshProUGUI healthText;
    public Image healthBar;
    public GameObject deathScreen;

    [Header("Efectos")]
    public GameObject hitEffect;
    public AudioClip hitSound;

    private int currentHealth;
    private bool isInvincible = false;
    private AudioSource audioSource;
    public PlayerForwardMovement isDashing;
    void Start()
    {
        currentHealth = maxHealth;
        audioSource = GetComponent<AudioSource>();

        UpdateHealthUI();

        // Ocultar pantalla de muerte al inicio
        if (deathScreen != null)
            deathScreen.SetActive(false);
    }

    public void TakeDamage(int damage = 1)
    {
        if (isInvincible || currentHealth <= 0 || isDashing) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        // Efectos de daño
        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        if (hitSound != null && audioSource != null)
            audioSource.PlayOneShot(hitSound);

        UpdateHealthUI();

        Debug.Log("Jugador golpeado! Salud restante: " + currentHealth);

        // Activar invencibilidad temporal
        if (currentHealth > 0)
        {
            StartCoroutine(InvincibilityCoroutine());
        }
        else
        {
            Die();
        }
    }

    private System.Collections.IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityTime);
        isInvincible = false;
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Salud: " + currentHealth + " / " + maxHealth;
        }

        if (healthBar != null)
        {
            healthBar.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        Debug.Log("Jugador murió!");

        // Mostrar pantalla de muerte
        if (deathScreen != null)
            deathScreen.SetActive(true);

        // Desactivar controles del jugador
        GetComponent<PlayerForwardMovement>().enabled = false;
        GetComponent<PlayerShooting>().enabled = false;

        // Opcional: reiniciar escena después de un tiempo
        Invoke("RestartScene", 3f);
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Método para curar al jugador
    public void Heal(int healAmount)
    {
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        UpdateHealthUI();
    }

    // Método para reiniciar salud
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        isInvincible = false;
    }

    public bool IsAlive()
    {
        return currentHealth > 0;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}