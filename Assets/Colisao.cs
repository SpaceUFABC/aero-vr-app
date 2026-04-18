using UnityEngine;
using Google.XR.Cardboard;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public class Colisao : MonoBehaviour
{
    private Rigidbody rb; // Referência ao Rigidbody do jogador
    // Referência à câmera principal
    private Camera _mainCamera;
    private const float _defaultFieldOfView = 60.0f;




    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // Obtém a referência ao Rigidbody
        _mainCamera = Camera.main; // Obtém a câmera principal da cena

        _mainCamera = Camera.main;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.brightness = 1.0f;

        if (!Api.HasDeviceParams())
        {
            Api.ScanDeviceParams();
        }

    }

    

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ObjetoColisaoFim"))
        {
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
