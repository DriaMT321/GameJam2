using UnityEngine;

public class RotacionSimple : MonoBehaviour
{
    // Velocidad de rotación en grados por segundo
    public float velocidadRotacion = 50f;

    void Update()
    {
        // Gira el objeto sobre su propio eje Y
        transform.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime);
    }
}
