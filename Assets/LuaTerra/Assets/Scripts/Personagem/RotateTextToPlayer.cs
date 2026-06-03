using UnityEngine;
using TMPro;

public class RotateTextToPlayer : MonoBehaviour
{
    private TextMeshPro textMesh;

    public Vector3 additionalRotation = Vector3.zero;

    private void Start()
    {
        // Obtenha o componente TextMeshPro no objeto atual
        textMesh = GetComponent<TextMeshPro>();
    }

    private void Update()
    {
        // Verifique se a câmera principal (a câmera do jogador) existe
        if (Camera.main != null)
        {
            // Obtenha a direção da visão do jogador em relação ao objeto TextMesh Pro
            Vector3 playerDirection = Camera.main.transform.position - transform.position;

            // Use Mathf.Atan2 para calcular o ângulo em relação ao eixo Y
            float angle = Mathf.Atan2(playerDirection.x, playerDirection.z) * Mathf.Rad2Deg;

            // Aplique a rotação adicional antes da rotação em relação à direção da câmera
            Quaternion targetRotation = Quaternion.Euler(0, angle + 180, 0);

            // Aplique a rotação ao objeto TextMesh Pro
            transform.rotation = targetRotation;
        }
    }
}
