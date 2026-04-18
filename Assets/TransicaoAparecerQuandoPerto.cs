using UnityEngine;
using TMPro;
using System.Collections;

public class TransicaoAparecerQuandoPerto : MonoBehaviour
{
    public Transform player;
    public float distanciaMaxima = 5f;
    public float velocidadeTransicao = 2f;

    private TextMeshPro textMesh;
    private bool objetoVisivel = false;

    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        textMesh.enabled = false;  // Comece com o TextMesh Pro desativado
    }

    void Update()
    {
        float distanciaAoJogador = Vector3.Distance(transform.position, player.position);

        if (distanciaAoJogador <= distanciaMaxima && !objetoVisivel)
        {
            objetoVisivel = true;
            StartCoroutine(FadeIn());
        }
        else if (distanciaAoJogador > distanciaMaxima && objetoVisivel)
        {
            objetoVisivel = false;
            StartCoroutine(FadeOut());
        }
    }

    IEnumerator FadeIn()
    {
        textMesh.enabled = true;  // Ative o TextMesh Pro
        yield return null;
    }

    IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(1f);  // Espere um segundo (ou qualquer outro tempo desejado)
        textMesh.enabled = false;  // Desative o TextMesh Pro
    }
}
