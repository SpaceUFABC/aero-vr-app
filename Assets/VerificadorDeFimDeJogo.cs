using Google.XR.Cardboard;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public class VerificadorDeFimDeJogo : MonoBehaviour
{
    private Camera _mainCamera;
    private const float _defaultFieldOfView = 60.0f;

    public void Start()
    {
        _mainCamera = Camera.main;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.brightness = 1.0f;

        if (!Api.HasDeviceParams())
        {
            Api.ScanDeviceParams();
        }

        
    }

    private void Update()
    {
        // Verifica a posição Z do jogador
        if (transform.position.z > 200)
        {
            // Se o jogador passar pela coordenada Z = -100, encerre o jogo
            EncerrarJogo();
        }
    }

    private void EncerrarJogo()
    {
        // Aqui você pode adicionar lógica para encerrar o jogo, como recarregar a cena ou exibir uma tela de game over
        // Neste exemplo, recarregaremos a cena atual
        StopXR();
        SceneManager.LoadScene(0);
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

