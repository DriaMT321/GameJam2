using UnityEngine;

public class HitboxColorChanger3D : MonoBehaviour
{
    public KeyCode keyToWatch; // La tecla que activa esta hitbox
    public Color defaultColor = Color.darkGreen;
    public Color pressedColor = Color.green;

    private Material matInstance;

    void Start()
    {
        // Crear una instancia del material para no modificar el original
        matInstance = GetComponent<Renderer>().material;
        matInstance.color = defaultColor;
    }

    void Update()
    {
        if (Input.GetKeyDown(keyToWatch))
        {
            matInstance.color = pressedColor;
        }
        else if (Input.GetKeyUp(keyToWatch))
        {
            matInstance.color = defaultColor;
        }
    }
}
