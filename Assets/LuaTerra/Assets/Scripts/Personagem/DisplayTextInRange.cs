using UnityEngine;
using TMPro;

public class DisplayTextInRange : MonoBehaviour
{
    public Transform player; // Referência ao objeto com a tag "Player".
    public float maxDistance = 5.0f; // Distância máxima para que o texto seja totalmente visível.
    private float initialAlpha; // Guarda o valor inicial da transparência.

    private void Start()
    {
        // Salva o valor inicial da transparência.
        initialAlpha = GetComponent<TextMeshProUGUI>().alpha;
    }

    private void Update()
    {
        if (player != null)
        {
            // Calcula a distância entre o jogador e o objeto de texto.
            float distance = Vector3.Distance(player.position, transform.position);

            // Ajusta a visibilidade do texto com base na distância.
            float alpha = Mathf.Clamp01(1.0f - distance / maxDistance);
            GetComponent<TextMeshProUGUI>().alpha = initialAlpha * alpha; // Ajusta a transparência baseada na distância.
        }
    }
}
