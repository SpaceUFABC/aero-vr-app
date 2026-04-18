using System.Collections;
using System.Collections.Generic;
using Google.XR.Cardboard;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Management;

public class VrModeBotao : MonoBehaviour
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
        StartCoroutine(StartXRWithDelay(buttonIndex));
    }

    private void ExitVR(int buttonIndex)
    {
        StopXR(buttonIndex);
        _isVrModeEnabledList[buttonIndex] = false;
    }

    private IEnumerator StartXRWithDelay(int buttonIndex)
    {
        // Aguarde 8 segundos antes de ativar o modo VR para o botão especificado
        yield return new WaitForSeconds(8.0f);

        Debug.Log("Initializing XR...");
        yield return XRGeneralSettings.Instance.Manager.InitializeLoader();

        if (XRGeneralSettings.Instance.Manager.activeLoader == null)
        {
            Debug.LogError("Initializing XR Failed.");
        }
        else
        {
            Debug.Log("XR initialized.");

            Debug.Log("Starting XR...");
            XRGeneralSettings.Instance.Manager.StartSubsystems();
            Debug.Log("XR started.");
            _isVrModeEnabledList[buttonIndex] = true;
        }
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

    private void OnVrButtonClick(int buttonIndex)
    {
        if (_isVrModeEnabledList[buttonIndex])
        {
            ExitVR(buttonIndex);
        }
        else
        {
            EnterVR(buttonIndex);
        }
    }
}
