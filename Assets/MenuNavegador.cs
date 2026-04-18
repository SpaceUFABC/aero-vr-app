using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuNavegador : MonoBehaviour
{
    public GameObject MenuUI;
    public GameObject Creditos;

    // Start is called before the first frame update
    public void CreditosUI()
    {
        MenuUI.SetActive(false);
        Creditos.SetActive(true);
    }

    // Update is called once per frame
    public void Menu()
    {
        MenuUI.SetActive(true);
        Creditos.SetActive(false);
    }
}
