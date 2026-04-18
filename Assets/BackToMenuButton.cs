using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BackToMenuButton : MonoBehaviour
{
    public Button backButton; // Referência ao botão de voltar ao menu

    private void Start()
    {
        // Adicione um ouvinte de clique ao botão
        backButton.onClick.AddListener(ReturnToMenu);
    }

    private void ReturnToMenu()
    {
        // Carrega a cena do menu (substitua "MenuScene" pelo nome da sua cena do menu)
        SceneManager.LoadScene("Menu");
    }
}
