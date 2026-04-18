using UnityEngine;

public class EstrelaPlaneta : MonoBehaviour
{
    public Transform star;           // Movimento da estrela
    public float speed = 1f;         // Velocidade de rotação

    private Vector3 rotationAxis;    // Eixo de rotação

    private void Start()
    {
        // Calcula o eixo de rotação em relação à estrela
        rotationAxis = Vector3.up;
    }

    private void Update()
    {
        // Rotaciona a esfera em torno da estrela
        transform.RotateAround(star.position, rotationAxis, speed * Time.deltaTime);
    }
}
