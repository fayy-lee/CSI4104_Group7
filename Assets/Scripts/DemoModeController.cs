
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.UI;

#if XR_HANDS_1_1_OR_NEWER
using UnityEngine.XR.Hands;
#endif

public class DemoModeController : MonoBehaviour
{
    public enum DemoMode
    {
        Desktop,
        SimulatedXR
    }

    [SerializeField] private DemoMode mode = DemoMode.Desktop;
    [SerializeField] private Camera desktopCamera;
    [SerializeField] private GameObject xrOrigin;
    [SerializeField] private GameObject xrInteractionSimulator;
    [SerializeField] private PlayerInteraction playerInteraction;

    private void Awake()
    {
        if (desktopCamera == null || xrOrigin == null ||
            xrInteractionSimulator == null || playerInteraction == null)
        {
            Debug.LogError(
                "DemoModeController requires camera, XR Origin, simulator, and PlayerInteraction references.",
                this);
            enabled = false;
            return;
        }

        bool useSimulatedXR = mode == DemoMode.SimulatedXR;

        Camera activeCamera = useSimulatedXR
            ? xrOrigin.GetComponentInChildren<Camera>(true)
            : desktopCamera;

        if (activeCamera == null)
        {
            Debug.LogError(
                "DemoModeController could not find a camera for the selected mode.",
                this);
            enabled = false;
            return;
        }

        desktopCamera.gameObject.SetActive(false);
        xrOrigin.SetActive(false);
        xrInteractionSimulator.SetActive(false);

        playerInteraction.playerCamera = activeCamera;

        if (useSimulatedXR)
        {
            if (!ConfigureSimulatedXRCanvas(activeCamera))
            {
                enabled = false;
                return;
            }

            xrOrigin.SetActive(true);
            ConfigureControllerModels();
            ConfigureControllerUIInteractors();
            ConfigureSimulatorPointing();
            xrInteractionSimulator.SetActive(true);
        }
        else
        {
            desktopCamera.gameObject.SetActive(true);
        }
    }

    private void Start()
    {
        if (mode == DemoMode.SimulatedXR)
            ConfigureSimulatedXRInputModule();
    }

    private bool ConfigureSimulatedXRCanvas(Camera xrCamera)
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();

        if (canvas == null)
        {
            Debug.LogError(
                "DemoModeController could not find the GameUI canvas for SimulatedXR.",
                this);
            return false;
        }

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = xrCamera;
        canvas.planeDistance = 2f;
        canvas.transform.localScale = Vector3.one;

        if (canvas.GetComponent<TrackedDeviceGraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();

        return true;
    }

    private void ConfigureControllerModels()
    {
        Transform[] childTransforms =
            xrOrigin.GetComponentsInChildren<Transform>(true);

        string[] modelNames =
        {
            "XR Controller Left",
            "XR Controller Right"
        };

        foreach (string modelName in modelNames)
        {
            Transform model = null;

            foreach (Transform childTransform in childTransforms)
            {
                if (childTransform.name == modelName)
                {
                    model = childTransform;
                    break;
                }
            }

            if (model == null)
            {
                Debug.LogWarning(
                    "Controller visual not found: " + modelName,
                    xrOrigin);
                continue;
            }

            model.gameObject.SetActive(true);

            foreach (Renderer modelRenderer in
                     model.GetComponentsInChildren<Renderer>(true))
            {
                modelRenderer.enabled = true;
            }
        }
    }

    private void ConfigureControllerUIInteractors()
    {
        NearFarInteractor[] interactors =
            xrOrigin.GetComponentsInChildren<NearFarInteractor>(true);

        if (interactors.Length == 0)
        {
            Debug.LogError(
                "DemoModeController could not find XR controller Near-Far Interactors.",
                xrOrigin);
            return;
        }

        foreach (NearFarInteractor interactor in interactors)
            interactor.enableUIInteraction = true;
    }

    private void ConfigureSimulatorPointing()
    {
        XRInteractionSimulator simulator =
            xrInteractionSimulator.GetComponent<XRInteractionSimulator>();

        if (simulator == null)
        {
            Debug.LogError(
                "DemoModeController could not find the XR Interaction Simulator component.",
                xrInteractionSimulator);
            return;
        }

        simulator.usePointAndClick = true;

#if XR_HANDS_1_1_OR_NEWER
        simulator.defaultPointAndClickHandedness = Handedness.Right;
#endif
    }

    private void ConfigureSimulatedXRInputModule()
    {
        EventSystem eventSystem = FindAnyObjectByType<EventSystem>();

        if (eventSystem == null)
        {
            Debug.LogError(
                "DemoModeController could not find an EventSystem for SimulatedXR.",
                this);
            return;
        }

        InputSystemUIInputModule desktopInputModule =
            eventSystem.GetComponent<InputSystemUIInputModule>();

        if (desktopInputModule == null)
        {
            Debug.LogError(
                "DemoModeController could not find the desktop InputSystemUIInputModule.",
                eventSystem);
            return;
        }

        XRUIInputModule xrInputModule =
            eventSystem.GetComponent<XRUIInputModule>();

        if (xrInputModule == null)
            xrInputModule = eventSystem.gameObject.AddComponent<XRUIInputModule>();

        xrInputModule.enableXRInput = true;
        xrInputModule.enableMouseInput = false;

        desktopInputModule.enabled = false;
    }
}
