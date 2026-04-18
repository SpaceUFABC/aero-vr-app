using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    public float rotationSpeed = 30.0f; // Velocidade de rotação em graus por segundo

    private void Update()
    {
        // Rotaciona a câmera em torno do eixo Z com a velocidade especificada
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }
}
