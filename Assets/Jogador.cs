using UnityEngine;
using UnityEngine.XR;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public class Jogador : MonoBehaviour
{
    public int pontuacao = 0;
    public TextMeshPro textoPontuacao; // Refer�ncia ao TextMeshPro onde a pontua��o ser� exibida
    private Rigidbody rb; // Refer�ncia ao Rigidbody do jogador
    private Camera mainCamera; // Refer�ncia � c�mera principal
    public float velocidade = 4f; // A velocidade constante do jogador em metros por segundo
    private const float _defaultFieldOfView = 60.0f;


    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // Obt�m a refer�ncia ao Rigidbody
        mainCamera = Camera.main; // Obt�m a c�mera principal da cena
        AtualizarPontuacaoUI();
    }

    private void FixedUpdate()
    {
        // Verifique se o Rigidbody foi atribu�do corretamente
        if (rb != null)
        {
            // Obt�m a dire��o da c�mera principal
            Vector3 direcao = mainCamera.transform.forward;

            // Calcula a velocidade do jogador na mesma dire��o da c�mera
            Vector3 velocidadeJogador = direcao * velocidade;

            // Aplica a velocidade ao Rigidbody do jogador
            rb.linearVelocity = velocidadeJogador;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ObjetoColisao"))
        {
            // Incrementa a pontua��o
            pontuacao++;

            // Aumenta a velocidade
            float aumentoDeVelocidade = 2 * pontuacao; // Aumento de velocidade por ponto
            velocidade += aumentoDeVelocidade;

            // Atualiza o TextMeshPro de pontua��o
            AtualizarPontuacaoUI();

            // Aplica uma for�a na dire��o -Z para lan�ar o jogador para frente
            LancaJogador();
        }

        else if (collision.gameObject.CompareTag("ObjetoColisaoFim"))
        {
            EncerrarJogo();
        }
    }

    private void LancaJogador()
    {
        // Cria um vetor na dire��o -Z
        Vector3 direcao = Vector3.back * 600000f*(1+(pontuacao+1)/10);

        // Aplica uma for�a ao Rigidbody para lan�ar o jogador na dire��o -Z
        rb.AddForce(direcao, ForceMode.Impulse);

        // Gera um valor aleat�rio entre -1 e 1 para determinar a dire��o Y (cima ou baixo)
        float aleatorioY = Random.Range(-1f, 1f);

        // Calcula a for�a na dire��o Y baseada no valor aleat�rio
        Vector3 forcaY = Vector3.up * 200000f * aleatorioY* (1 + (pontuacao + 1) / 10); // Ajuste a for�a de acordo com suas necessidades

        // Aplica a for�a na dire��o Y
        rb.AddForce(forcaY, ForceMode.Impulse);
    }



    private void AtualizarPontuacaoUI()
    {
        // Verifique se o TextMeshPro foi atribu�do corretamente
        if (textoPontuacao != null)
        {
            // Atualiza o TextMeshPro para exibir a pontua��o atual
            textoPontuacao.text = "Placar: " + pontuacao.ToString();
        }
    }
    private void EncerrarJogo()
    {
        // Aqui voc� pode adicionar l�gica para encerrar o jogo, como recarregar a cena ou exibir uma tela de game over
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
