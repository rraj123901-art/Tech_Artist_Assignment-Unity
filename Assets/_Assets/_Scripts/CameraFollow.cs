using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance;

    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -10f);

    [Header("Smoothing")]
    [SerializeField] private float positionSmooth = 0.6f;
    [SerializeField] private float rotationSmooth = 8f;
    [SerializeField] private Vector3 lookOffset = new Vector3(0f, 0.5f, 0f);

    [Header("FOV")]
    [SerializeField] private float fovKick = 12f;
    [SerializeField] private float fovKickTime = 0.35f;

    [Header("Shake")]
    [SerializeField] private float defaultShakeTime = 0.15f;
    [SerializeField] private float defaultShakeStrength = 0.25f;

    private Transform t;
    private Camera cam;

    private float baseFov;
    private float targetFov;

    private float shakeTime;
    private float shakeStrength;

    void Awake()
    {
        Instance = this;

        t = transform;
        cam = GetComponent<Camera>();

        baseFov = cam.fieldOfView;
        targetFov = baseFov;
    }

    void LateUpdate()
    {
        if (!target) return;

        Follow();
        Rotate();
        UpdateFOV();
    }

    void Follow()
    {
        Vector3 desired = target.position + offset;

        Vector3 pos = Vector3.Lerp(
            t.position,
            desired,
            positionSmooth * Time.deltaTime * 60f
        );

        if (shakeTime > 0f)
        {
            shakeTime -= Time.deltaTime;

            float strength = shakeStrength * (shakeTime / defaultShakeTime);

            pos.x += Random.Range(-1f, 1f) * strength * 0.8f;
            pos.y += Random.Range(-1f, 1f) * strength * 0.8f;

            shakeStrength *= 0.92f;
        }

        t.position = pos;
    }

    void Rotate()
    {
        Vector3 dir = (target.position + lookOffset) - t.position;
        Quaternion rot = Quaternion.LookRotation(dir);

        t.rotation = Quaternion.Slerp(
            t.rotation,
            rot,
            rotationSmooth * Time.deltaTime * 60f
        );
    }

    void UpdateFOV()
    {
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * 8f);
    }

    public void TriggerCameraShake(float duration = -1f, float strength = -1f)
    {
        if (duration < 0) duration = defaultShakeTime;
        if (strength < 0) strength = defaultShakeStrength;

        shakeTime = Mathf.Max(shakeTime, duration);
        shakeStrength = Mathf.Max(shakeStrength, strength);
    }

    public void TriggerFOVKick()
    {
        StopAllCoroutines();
        StartCoroutine(FOVRoutine());
    }

    IEnumerator FOVRoutine()
    {
        targetFov = baseFov + fovKick;
        yield return new WaitForSeconds(fovKickTime);
        targetFov = baseFov;
    }
}