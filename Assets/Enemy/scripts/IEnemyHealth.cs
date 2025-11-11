using UnityEngine;

public interface IEnemyHealth
{
    void ProcessHit(RaycastHit hit); // Mantener por si acaso
    void OnHit(Vector3 hitPoint, Collider hitCollider);
    void TakeBulletDamage(int damage, Vector3 hitPoint, Collider hitCollider); // NUEVO MÉTODO
}