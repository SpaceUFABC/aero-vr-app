using UnityEngine;

public class GirarZ : MonoBehaviour
{
    public float velocidadeDeRotacao = 90.0f; // Velocidade de rotação em graus por segundo

    void Update()
    {
        // Obtém o eixo Z atual da rotação
        float eixoZAtual = transform.rotation.eulerAngles.z;

        // Calcula o novo ângulo de rotação
        float novoEixoZ = eixoZAtual + (velocidadeDeRotacao * Time.deltaTime);

        // Aplica a nova rotação apenas no eixo Z
        transform.rotation = Quaternion.Euler(0, 0, novoEixoZ);
    }
}
