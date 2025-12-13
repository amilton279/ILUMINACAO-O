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
    public Camera firstPersonCam;
    public Camera dynamicCam;

    Camera activeCam;

    [Header("Zoom Plano Médio")]
    public float zoomFOV = 25f;
    public float zoomSpeed = 5f;
    float mediumOriginalFOV;

    [Header("Transição Suave")]
    public float transitionSpeed = 2f;

    [Header("Primeira Pessoa")]
    public float mouseSensitivity = 2f;
    public float moveSpeed = 5f;
    float xRotation = 0f;

    [Header("Câmara Dinâmica")]
    public Transform[] pathPoints;
    public float pathSpeed = 2f;
    public float waitTimeAtPoint = 1.5f;
    bool isDynamicActive = false;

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

        if (keyboard.digit5Key.wasReleasedThisFrame)
            SwitchCamera(firstPersonCam);

        if (keyboard.digit6Key.wasReleasedThisFrame)
            StartDynamicCamera();

        HandleZoom();
        HandleFirstPerson();

        if (activeCam != firstPersonCam)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void ActivateCamera(Camera cam)
    {
        isDynamicActive = false;

        mainCam.enabled = false;
        wideCam.enabled = false;
        mediumCam.enabled = false;
        closeCam.enabled = false;
        orthoCam.enabled = false;
        firstPersonCam.enabled = false;
        dynamicCam.enabled = false;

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

        float targetFOV = keyboard.zKey.isPressed ? zoomFOV : mediumOriginalFOV;

        mediumCam.fieldOfView = Mathf.Lerp(
            mediumCam.fieldOfView,
            targetFOV,
            Time.deltaTime * zoomSpeed
        );
    }

    void HandleFirstPerson()
    {
        if (activeCam != firstPersonCam) return;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        if (mouse == null || keyboard == null) return;

        float mouseX = mouse.delta.x.ReadValue() * mouseSensitivity;
        float mouseY = mouse.delta.y.ReadValue() * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        firstPersonCam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        firstPersonCam.transform.parent.Rotate(Vector3.up * mouseX);

        Vector3 move = Vector3.zero;
        if (keyboard.wKey.isPressed) move += Vector3.forward;
        if (keyboard.sKey.isPressed) move += Vector3.back;
        if (keyboard.aKey.isPressed) move += Vector3.left;
        if (keyboard.dKey.isPressed) move += Vector3.right;

        firstPersonCam.transform.parent.Translate(move * moveSpeed * Time.deltaTime);
    }

    void StartDynamicCamera()
    {
        StopAllCoroutines();
        ActivateCamera(dynamicCam);
        isDynamicActive = true;
        StartCoroutine(DynamicCameraPath());
    }

    IEnumerator DynamicCameraPath()
    {
        if (pathPoints.Length == 0) yield break;

        int index = 0;

        while (isDynamicActive)
        {
            Transform targetPoint = pathPoints[index];

            Vector3 startPos = dynamicCam.transform.position;
            Quaternion startRot = dynamicCam.transform.rotation;

            Vector3 targetPos = targetPoint.position;
            Quaternion targetRot = targetPoint.rotation;

            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * pathSpeed;
                dynamicCam.transform.position = Vector3.Lerp(startPos, targetPos, t);
                dynamicCam.transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
                yield return null;
            }

            yield return new WaitForSeconds(waitTimeAtPoint);
            index = (index + 1) % pathPoints.Length;
        }
    }
}
