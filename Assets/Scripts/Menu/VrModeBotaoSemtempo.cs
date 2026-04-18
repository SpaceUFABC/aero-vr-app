using Google.XR.Cardboard;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Management;

public class VrModeBotaoSemTempo : MonoBehaviour
{
    private const float _defaultFieldOfView = 60.0f;
    private Camera _mainCamera;
    private List<bool> _isVrModeEnabledList = new List<bool>();
    public List<Button> vrButtons;

    public void Start()
    {
        _mainCamera = Camera.main;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.brightness = 1.0f;

        if (!Api.HasDeviceParams())
        {
            Api.ScanDeviceParams();
        }

        for (int i = 0; i < vrButtons.Count; i++)
        {
            _isVrModeEnabledList.Add(false);
            int buttonIndex = i;
            vrButtons[i].onClick.AddListener(() => OnVrButtonClick(buttonIndex));
        }
    }

    public void Update()
    {
        for (int i = 0; i < _isVrModeEnabledList.Count; i++)
        {
            if (_isVrModeEnabledList[i])
            {
                if (Api.IsCloseButtonPressed)
                {
                    ExitVR(i);
                }

                if (Api.IsGearButtonPressed)
                {
                    Api.ScanDeviceParams();
                }

                Api.UpdateScreenParams();
            }
        }
    }

    private void EnterVR(int buttonIndex)
    {
        StartCoroutine(EnterVRWithDelay(buttonIndex, 1.0f)); // Atraso de 1 segundo
    }

    private void ExitVR(int buttonIndex)
    {
        StopXR(buttonIndex);
        _isVrModeEnabledList[buttonIndex] = false;
    }

    private void StopXR(int buttonIndex)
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

    private IEnumerator EnterVRWithDelay(int buttonIndex, float delay)
    {
        // Aguarde o tempo especificado antes de marcar o modo VR como desativado
        yield return new WaitForSeconds(delay);

        _isVrModeEnabledList[buttonIndex] = false;
    }

    private void OnVrButtonClick(int buttonIndex)
    {
        EnterVR(buttonIndex); // Ao pressionar o botão, o VR será desativado após 1 segundo
    }
}
