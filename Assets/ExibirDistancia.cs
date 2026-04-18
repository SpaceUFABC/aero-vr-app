using UnityEngine;
using TMPro;

public class ExibirDistancia : MonoBehaviour
{
    public Transform jogador; // Referência ao transform do jogador
    public Transform objetoParaMedirDistancia; // Referência ao transform do objeto para medir a distância
    public TextMeshPro textoDistancia; // Referência ao TextMeshPro para exibir a distância

    private void Update()
    {
        // Verifica se há referências válidas
        if (jogador == null || objetoParaMedirDistancia == null || textoDistancia == null)
        {
            Debug.LogWarning("Certifique-se de configurar as referências corretamente no inspector.");
            return;
        }

        // Calcula a distância entre o jogador e o objeto para medir a distância
        float distancia = Vector3.Distance(jogador.position, objetoParaMedirDistancia.position);

        // Exibe a distância no TextMeshPro
        textoDistancia.text = distancia.ToString("F2") + " m";
    }
}
