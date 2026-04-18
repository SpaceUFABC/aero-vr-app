using UnityEngine;
using UnityEngine.XR;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public class Jogador : MonoBehaviour
{
    public int pontuacao = 0;
    public TextMeshPro textoPontuacao; // Referência ao TextMeshPro onde a pontuação será exibida
    private Rigidbody rb; // Referência ao Rigidbody do jogador
    private Camera mainCamera; // Referência à câmera principal
    public float velocidade = 4f; // A velocidade constante do jogador em metros por segundo
    private const float _defaultFieldOfView = 60.0f;


    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // Obtém a referência ao Rigidbody
        mainCamera = Camera.main; // Obtém a câmera principal da cena
        AtualizarPontuacaoUI();
    }

    private void FixedUpdate()
    {
        // Verifique se o Rigidbody foi atribuído corretamente
        if (rb != null)
        {
            // Obtém a direção da câmera principal
            Vector3 direcao = mainCamera.transform.forward;

            // Calcula a velocidade do jogador na mesma direção da câmera
            Vector3 velocidadeJogador = direcao * velocidade;

            // Aplica a velocidade ao Rigidbody do jogador
            rb.velocity = velocidadeJogador;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ObjetoColisao"))
        {
            // Incrementa a pontuação
            pontuacao++;

            // Aumenta a velocidade
            float aumentoDeVelocidade = 2 * pontuacao; // Aumento de velocidade por ponto
            velocidade += aumentoDeVelocidade;

            // Atualiza o TextMeshPro de pontuação
            AtualizarPontuacaoUI();

            // Aplica uma força na direção -Z para lançar o jogador para frente
            LancaJogador();
        }

        else if (collision.gameObject.CompareTag("ObjetoColisaoFim"))
        {
            EncerrarJogo();
        }
    }

    private void LancaJogador()
    {
        // Cria um vetor na direção -Z
        Vector3 direcao = Vector3.back * 600000f*(1+(pontuacao+1)/10);

        // Aplica uma força ao Rigidbody para lançar o jogador na direção -Z
        rb.AddForce(direcao, ForceMode.Impulse);

        // Gera um valor aleatório entre -1 e 1 para determinar a direção Y (cima ou baixo)
        float aleatorioY = Random.Range(-1f, 1f);

        // Calcula a força na direção Y baseada no valor aleatório
        Vector3 forcaY = Vector3.up * 200000f * aleatorioY* (1 + (pontuacao + 1) / 10); // Ajuste a força de acordo com suas necessidades

        // Aplica a força na direção Y
        rb.AddForce(forcaY, ForceMode.Impulse);
    }



    private void AtualizarPontuacaoUI()
    {
        // Verifique se o TextMeshPro foi atribuído corretamente
        if (textoPontuacao != null)
        {
            // Atualiza o TextMeshPro para exibir a pontuação atual
            textoPontuacao.text = "Placar: " + pontuacao.ToString();
        }
    }
    private void EncerrarJogo()
    {
        // Aqui você pode adicionar lógica para encerrar o jogo, como recarregar a cena ou exibir uma tela de game over
        // Neste exemplo, recarregaremos a cena atual
        StopXR();
        SceneManager.LoadScene(0);
    }

    private void StopXR()
    {
        Debug.Log("Stopping XR...");
        XRGeneralSettings.Instance.Manager.StopSubsystems();
        Debug.Log("XR stopped.");

        Debug.Log("Deinitializing XR...");
        XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        Debug.Log("XR deinitialized.");

        mainCamera.ResetAspect();
        mainCamera.fieldOfView = _defaultFieldOfView;
    }
}
