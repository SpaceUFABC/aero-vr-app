
using Google.XR.Cardboard;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public class TrocarCenaMenu : MonoBehaviour
{
    public int cenaAtualNumero;
    public float tempoParaTrocar = 30.0f; // Tempo em segundos antes da troca de cena
    private float tempoDecorrido = 0.0f;
    public Camera mainCamera;
    private const float _defaultFieldOfView = 60.0f;

    public TextMeshPro textoTempoRestante; // Referência ao TextMeshPro 3D para mostrar o tempo restante

    void Start()
    {
        textoTempoRestante.text = "Tempo Restante: " + tempoParaTrocar.ToString("F1");

        mainCamera = Camera.main;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.brightness = 1.0f;

        if (!Api.HasDeviceParams())
        {
            Api.ScanDeviceParams();
        }
    }

    void Update()
    {
        tempoDecorrido += Time.deltaTime;
        float tempoRestante = Mathf.Max(0, tempoParaTrocar - tempoDecorrido);

        if (tempoRestante <= 0)
        {
            StopXR();
            SceneManager.LoadScene(0);
        }

    

        textoTempoRestante.text = "Tempo: " + tempoRestante.ToString("F1");
    }




    private void StopXR()
    {
        Debug.Log("Stopping XR...");
        XRGeneralSettings.Instance.Manager.StopSubsystems();
        Debug.Log("XR stopped.");

        Debug.Log("Deinitializing XR...");
        XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        Debug.Log("XR deinitialized.");

        mainCamera.ResetAspect();
        mainCamera.fieldOfView = _defaultFieldOfView;
    }
}
