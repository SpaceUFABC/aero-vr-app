using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.XR.Management;

public class TrocarCenaAposTempo : MonoBehaviour
{
    public int cenaAtualNumero;   // Número da cena atual (build index)
    public int proximaCenaNumero; // Número da próxima cena (build index)
    public float tempoParaTrocar = 30.0f; // Tempo em segundos antes da troca de cena
    private float tempoDecorrido = 0.0f;
    private Camera _mainCamera;
    private const float _defaultFieldOfView = 60.0f;

    public TextMeshPro textoTempoRestante; // Referência ao TextMeshPro 3D para mostrar o tempo restante

    void Start()
    {
        textoTempoRestante.text = "Tempo Restante: " + tempoParaTrocar.ToString("F1");
    }

    void Update()
    {
        tempoDecorrido += Time.deltaTime;
        float tempoRestante = Mathf.Max(0, tempoParaTrocar - tempoDecorrido);

        if (tempoRestante <= 0)
        {
            TrocarParaProximaCena();
        }

        else if (tempoRestante <= 0 & (proximaCenaNumero == 0)) 
        {
            StopXR();
            SceneManager.LoadScene(proximaCenaNumero);
        }

        textoTempoRestante.text = "Tempo: " + tempoRestante.ToString("F1");
    }

    void TrocarParaProximaCena()
    {
        SceneManager.LoadScene(proximaCenaNumero);
    }


    private void StopXR()
    {
        Debug.Log("Stopping XR...");
        XRGeneralSettings.Instance.Manager.StopSubsystems();
        Debug.Log("XR stopped.");

        Debug.Log("Deinitializing XR...");
        XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        Debug.Log("XR deinitialized.");

        _mainCamera.ResetAspect();
        _mainCamera.fieldOfView = _defaultFieldOfView;
    }
}
