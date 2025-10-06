using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Componentes del Enemigo")]
    public string headTag = "Head";
    public string bodyTag = "Body";
    public GameObject deathEffect;

    [Header("Referencias")]
    public Transform headTransform;
    public Collider headCollider;
    public Collider bodyCollider;

    private PlayerScoreSystem playerScore;
    private bool isDead = false;
    private EnemyShooting enemyShooting;

    void Start()
    {
        playerScore = FindAnyObjectByType<PlayerScoreSystem>();
        enemyShooting = GetComponent<EnemyShooting>();

        if (headCollider == null)
        {
            headCollider = FindHeadCollider();
        }
    }

    public void OnHit(Vector3 hitPoint, Collider hitCollider)
    {
        if (isDead) return;

        bool isHeadshot = IsHeadshot(hitCollider);

        if (playerScore != null)
        {
            playerScore.AddPoints(isHeadshot, hitPoint);
        }

        Die(isHeadshot, hitPoint);
    }

    bool IsHeadshot(Collider hitCollider)
    {
        if (hitCollider == headCollider) return true;
        if (hitCollider.CompareTag(headTag)) return true;
        if (hitCollider.name.ToLower().Contains("head")) return true;
        return false;
    }

    Collider FindHeadCollider()
    {
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            if (col.CompareTag(headTag) || col.name.ToLower().Contains("head"))
            {
                return col;
            }
        }
        return null;
    }

    void Die(bool wasHeadshot, Vector3 hitPoint)
    {
        isDead = true;

        // Desactivar el disparo enemigo al morir
        if (enemyShooting != null)
            enemyShooting.enabled = false;

        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        Debug.Log("Enemigo eliminado: " + (wasHeadshot ? "HEADSHOT" : "Bodyshot"));
        Destroy(gameObject, 0.1f); // Pequeño delay para que se ejecuten los efectos
    }

    public void ProcessHit(RaycastHit hit)
    {
        OnHit(hit.point, hit.collider);
    }
}