using UnityEngine;
using TMPro;

public class Pontuacao : MonoBehaviour
{
    public int pontuacao = 0;
    public TextMeshPro textoPontuacao; // Referência ao TextMeshPro onde a pontuação será exibida
    private Rigidbody rb; // Referência ao Rigidbody do jogador

    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // Obtém a referência ao Rigidbody
        AtualizarPontuacaoUI();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ObjetoColisao"))
        {
            // Incrementa a pontuação
            pontuacao++;

            // Atualiza o TextMeshPro de pontuação
            AtualizarPontuacaoUI();

            // Aplica uma força na direção -Z para lançar o jogador para frente
            LancaJogador();
        }
    }

    private void LancaJogador()
    {
        // Cria um vetor na direção -Z
        Vector3 direcao = -transform.forward;

        // Calcula a força baseada na pontuação atual
        float forca = 300000 * (pontuacao + 1);

        // Aplica uma força ao Rigidbody para lançar o jogador
        rb.AddForce(direcao * forca, ForceMode.Impulse);
    }

    private void AtualizarPontuacaoUI()
    {
        // Atualiza o TextMeshPro para exibir a pontuação atual
        textoPontuacao.text = "Pontuação: " + pontuacao.ToString();
    }
}
