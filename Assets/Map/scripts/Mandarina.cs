using UnityEngine;

public class AutoDestroyAfterTime : MonoBehaviour
{
    // Tiempo en segundos antes de destruir el objeto
    public float destroyTime = 152f;

    void Start()
    {
        // Llama a Destroy después de destroyTime segundos
        Destroy(gameObject, destroyTime);
    }
}
