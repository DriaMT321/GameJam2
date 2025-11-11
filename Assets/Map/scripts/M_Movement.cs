using UnityEngine;

public class AutoMove : MonoBehaviour
{
    [Header("Velocidad de movimiento")]
    [SerializeField] private float velocidad = 5f;

    void Update()
    {
        // Mover hacia adelante (en la dirección del eje Z local)
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }
}
