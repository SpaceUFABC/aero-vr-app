using UnityEngine;
using UnityEngine.XR;

public class MovimentoDoJogador : MonoBehaviour
{
    // A velocidade constante do astronauta em metros por segundo
    public float speed = 5f;

    // A refer�ncia � c�mera principal
    private Camera mainCamera;

    // O rigidbody do astronauta
    private Rigidbody rb;

    // Inicializa as vari�veis
    void Start()
    {
        // Obt�m a c�mera principal da cena
        mainCamera = Camera.main;

        // Obt�m o rigidbody do astronauta
        rb = GetComponent<Rigidbody>();
    }

    // Atualiza a f�sica do astronauta
    void FixedUpdate()
    {
        // Obt�m a dire��o da c�mera principal
        Vector3 direction = mainCamera.transform.forward;

        // Calcula a velocidade do astronauta na mesma dire��o da c�mera
        Vector3 velocity = direction * speed;

        // Aplica a velocidade ao rigidbody do astronauta
        rb.linearVelocity = velocity;
    }
}