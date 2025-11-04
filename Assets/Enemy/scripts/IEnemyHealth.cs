using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEnemyHealth
{
    void ProcessHit(RaycastHit hit);
    void OnHit(Vector3 hitPoint, Collider hitCollider);
}