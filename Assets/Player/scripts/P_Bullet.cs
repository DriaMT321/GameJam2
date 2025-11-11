using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Configuración de Bala")]
    public int damage = 1;
    public float lifetime = 3f;
    public GameObject hitEffect;
    public string[] targetTags = { "Enemy", "Head", "Body" };

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Verificar si golpeó el Goal - DESTRUIR BALA INMEDIATAMENTE
        if (collision.gameObject.CompareTag("Goal"))
        {
            Debug.Log($"🎯 Bala destruida por Goal: {collision.gameObject.name}");
            Destroy(gameObject);
            return; // Salir inmediatamente
        }

        // Verificar si golpeó un objetivo válido
        foreach (string targetTag in targetTags)
        {
            if (collision.gameObject.CompareTag(targetTag))
            {
                OnHitTarget(collision);
                break;
            }
        }

        Destroy(gameObject);
    }

    void OnHitTarget(Collision collision)
    {
        IEnemyHealth enemyHealth = collision.collider.GetComponent<IEnemyHealth>() ??
                                  collision.collider.GetComponentInParent<IEnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeBulletDamage(damage, collision.contacts[0].point, collision.collider);
            Debug.Log($"🎯 Bala impactó en: {collision.gameObject.name}");
        }

        if (hitEffect != null)
        {
            Instantiate(hitEffect, collision.contacts[0].point, Quaternion.identity);
        }
    }
}