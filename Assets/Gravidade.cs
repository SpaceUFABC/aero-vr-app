using UnityEngine;

public class QuedaSobGravidade : MonoBehaviour
{
    public float forcaGravidade = 9.8f; // Valor da força da gravidade (9.8 m/s^2 é o valor padrão na Terra)
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Certifique-se de que o RigidBody tenha gravidade desligada, pois aplicaremos nossa própria força de gravidade
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        // Aplica uma força de gravidade para baixo no eixo Y
        Vector3 forca = new Vector3(0, -forcaGravidade * rb.mass, 0);
        rb.AddForce(forca);
    }
}
