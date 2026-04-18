using UnityEngine;

public class ExcluirAoAproximar : MonoBehaviour
{
    public Transform jogador;       // Referência ao Transform do jogador
    public float distanciaMinima = 5.0f; // Distância mínima para a exclusão do GameObject

    void Update()
    {
        if (jogador == null)
            return; // Não faz nada se a referência ao jogador for nula

        float distanciaParaJogador = Vector3.Distance(transform.position, jogador.position);

        if (distanciaParaJogador <= distanciaMinima)
        {
            // Destroi o GameObject quando o jogador está próximo o suficiente
            Destroy(gameObject);
        }
    }
}
