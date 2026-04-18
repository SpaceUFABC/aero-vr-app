using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Importe o namespace do TextMeshProUGUI

public class GerenciadorDeCenas : MonoBehaviour
{
    public GameObject LoadingScreen;
    public GameObject MenuUI;
    public GameObject InstrucoesShuttle;
    public TextMeshProUGUI timerText; // Adicione uma referência ao TextMeshProUGUI
    public TextMeshProUGUI timerText2;
    public void LoadScene(int sceneId)
    {
        StartCoroutine(ShowLoadingScreenFor7Seconds(sceneId));
    }

    IEnumerator ShowLoadingScreenFor7Seconds(int sceneId)
    {
        
        MenuUI.SetActive(false);

        if (sceneId == 4)
        {
            InstrucoesShuttle.SetActive(true);
            timerText2.gameObject.SetActive(true);

            float timer2 = 10.0f; // Defina o tempo inicial em segundos para o timerText2

            while (timer2 > 0)
            {
                // Atualize o temporizador
                timer2 -= Time.deltaTime;

                // Atualize o TextMeshProUGUI com o tempo formatado
                int seconds2 = Mathf.CeilToInt(timer2);
                timerText2.text = seconds2.ToString();

                yield return null;
            }
            if (timer2 <= 0)
            {
                SceneManager.LoadScene(4);
            }
        }


        else
        {
            LoadingScreen.SetActive(true);
        }

        timerText.gameObject.SetActive(true); // Ative o TextMeshProUGUI para mostrar o temporizador

        float timer = 10.0f; // Defina o tempo inicial em segundos

        while (timer > 0)
        {
            // Atualize o temporizador
            timer -= Time.deltaTime;

            // Atualize o TextMeshProUGUI com o tempo formatado
            int seconds = Mathf.CeilToInt(timer);
            timerText.text = seconds.ToString();

            yield return null;
        }

        // Após o contador de 7 segundos, desative o temporizador
        timerText.gameObject.SetActive(false);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            // Atualize uma barra de progresso na tela de transição, se desejar.

            yield return null;
        }

        // A cena foi carregada, agora você pode desativar a tela de transição.
        LoadingScreen.SetActive(false);
    }
}
