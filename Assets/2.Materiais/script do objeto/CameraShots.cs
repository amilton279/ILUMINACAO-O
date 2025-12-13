using UnityEngine;
using UnityEngine.InputSystem;

public class CameraShots : MonoBehaviour
{
    public Camera mainCam;
    public Camera wideCam;
    public Camera mediumCam;
    public Camera closeCam;
    public Camera orthoCam;

    void Start()
    {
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
    }

    void ActivateCamera(Camera cam)
    {
        mainCam.enabled = false;
        wideCam.enabled = false;
        mediumCam.enabled = false;
        closeCam.enabled = false;
        orthoCam.enabled = false;

        cam.enabled = true;
    }
}
