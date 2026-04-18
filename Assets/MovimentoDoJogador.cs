using UnityEngine;
using UnityEngine.XR;

public class MovimentoDoJogador : MonoBehaviour
{
    // A velocidade constante do astronauta em metros por segundo
    public float speed = 5f;

    // A referência à câmera principal
    private Camera mainCamera;

    // O rigidbody do astronauta
    private Rigidbody rb;

    // Inicializa as variáveis
    void Start()
    {
        // Obtém a câmera principal da cena
        mainCamera = Camera.main;

        // Obtém o rigidbody do astronauta
        rb = GetComponent<Rigidbody>();
    }

    // Atualiza a física do astronauta
    void FixedUpdate()
    {
        // Obtém a direção da câmera principal
        Vector3 direction = mainCamera.transform.forward;

        // Calcula a velocidade do astronauta na mesma direção da câmera
        Vector3 velocity = direction * speed;

        // Aplica a velocidade ao rigidbody do astronauta
        rb.velocity = velocity;
    }
}