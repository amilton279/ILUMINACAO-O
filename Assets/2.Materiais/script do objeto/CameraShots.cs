using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CameraShots : MonoBehaviour
{
    public Camera mainCam;
    public Camera wideCam;
    public Camera mediumCam;
    public Camera closeCam;
    public Camera orthoCam;

    Camera activeCam;

    [Header("Zoom Plano Médio")]
    public float zoomFOV = 25f;
    public float zoomSpeed = 5f;
    float mediumOriginalFOV;

    [Header("Transição Suave")]
    public float transitionSpeed = 2f;

    void Start()
    {
        mediumOriginalFOV = mediumCam.fieldOfView;
        ActivateCamera(mainCam);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.digit0Key.wasReleasedThisFrame)
            SwitchCamera(mainCam);

        if (keyboard.digit1Key.wasReleasedThisFrame)
            SwitchCamera(wideCam);

        if (keyboard.digit2Key.wasReleasedThisFrame)
            SwitchCamera(mediumCam);

        if (keyboard.digit3Key.wasReleasedThisFrame)
            SwitchCamera(closeCam);

        if (keyboard.digit4Key.wasReleasedThisFrame)
            SwitchCamera(orthoCam);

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

    void SwitchCamera(Camera newCam)
    {
        if (activeCam == newCam) return;

        StopAllCoroutines();
        StartCoroutine(SmoothTransition(activeCam, newCam));
    }

    IEnumerator SmoothTransition(Camera fromCam, Camera toCam)
    {
        toCam.enabled = true;

        Vector3 startPos = fromCam.transform.position;
        Quaternion startRot = fromCam.transform.rotation;

        Vector3 targetPos = toCam.transform.position;
        Quaternion targetRot = toCam.transform.rotation;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * transitionSpeed;
            toCam.transform.position = Vector3.Lerp(startPos, targetPos, t);
            toCam.transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
            yield return null;
        }

        ActivateCamera(toCam);
    }

    void HandleZoom()
    {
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
