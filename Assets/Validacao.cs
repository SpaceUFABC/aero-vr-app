using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Validacao : MonoBehaviour
{
    private TMP_InputField input;

    public GameObject telaValidacao;
    public GameObject telaMenu;



    // Start is called before the first frame update
    void Start()
    {
        input = GetComponent<TMP_InputField>();
        telaValidacao.SetActive(true);
        telaMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Validar()
    {
        switch (input.text)
        {
            case "S4L4_UFABC":
                telaValidacao.SetActive(false);
                telaMenu.SetActive(true);
                break;

        }
    }
}
