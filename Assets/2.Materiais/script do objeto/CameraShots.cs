using UnityEngine;
using UnityEngine.InputSystem;

public class CameraShots : MonoBehaviour
{
    public Camera mainCam;
    public Camera wideCam;
    public Camera mediumCam;
    public Camera closeCam;
    public Camera orthoCam;

    // Câmara atualmente ativa
    Camera activeCam;

    [Header("Zoom Plano Médio")]
    public float zoomFOV = 25f;
    public float zoomSpeed = 5f;

    float mediumOriginalFOV;

    void Start()
    {
        // Guarda o FOV original do plano médio
        mediumOriginalFOV = mediumCam.fieldOfView;

        ActivateCamera(mainCam);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.digit0Key.wasReleasedThisFrame)
            ActivateCamera(mainCam);

        if (keyboard.digit1Key.wasReleasedThisFrame)
            ActivateCamera(wideCam);

        if (keyboard.digit2Key.wasReleasedThisFrame)
            ActivateCamera(mediumCam);

        if (keyboard.digit3Key.wasReleasedThisFrame)
            ActivateCamera(closeCam);

        if (keyboard.digit4Key.wasReleasedThisFrame)
            ActivateCamera(orthoCam);

        HandleZoom();
    }

    void ActivateCamera(Camera cam)
    {
        mainCam.enabled = false;
        wideCam.enabled = false;
        mediumCam.enabled = false;
        closeCam.enabled = false;
        orthoCam.enabled = false;

        cam.enabled = true;
        activeCam = cam;
    }

    void HandleZoom()
    {
        // Só permite zoom se a câmara ativa for a de plano médio
        if (activeCam != mediumCam) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float targetFOV = keyboard.zKey.isPressed
            ? zoomFOV
            : mediumOriginalFOV;

        mediumCam.fieldOfView = Mathf.Lerp(
            mediumCam.fieldOfView,
            targetFOV,
            Time.deltaTime * zoomSpeed
        );
    }
}
