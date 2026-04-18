using System.Collections;
using UnityEngine;
using TMPro;

public class timer : MonoBehaviour
{
    public TextMeshProUGUI timerText; // Use TextMeshProUGUI para Text Mesh
    private float timeRemaining = 10.0f; // Defina o tempo inicial em segundos

    private void Start()
    {
        // Inicialize o texto do temporizador com o tempo restante
        UpdateTimerText();
    }

    private void Update()
    {
        // Decrementa o tempo restante a cada quadro
        timeRemaining -= Time.deltaTime;

        // Verifica se o tempo chegou a zero ou menos
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            // Faça algo quando o tempo acabar, como carregar outra cena ou ativar algum evento.
        }

        // Atualiza o texto do temporizador a cada quadro
        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        // Formate o tempo restante em minutos e segundos
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        // Atualize o Text Mesh com o tempo formatado
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
