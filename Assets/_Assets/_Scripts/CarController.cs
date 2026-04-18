using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CarController : MonoBehaviour
{
    [Header("Lane")]
    [SerializeField] private Vector2 laneBounds = new Vector2(-8f, 8f);
    [SerializeField] private int laneCount = 5;
    [SerializeField] private float laneSpeed = 45f;
    [SerializeField] private float snapThreshold = 0.02f;

    [Header("Input")]
    [SerializeField] private float swipeThreshold = 60f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 4.5f;
    [SerializeField] private float jumpDuration = 0.85f;

    [Header("Feedback")]
    [SerializeField] private float tiltAngle = 18f;
    [SerializeField] private float tiltSpeed = 10f;

    [Header("Scale")]
    [SerializeField] private float stretch = 1.25f;
    [SerializeField] private float squash = 0.75f;
    [SerializeField] private float scaleSpeed = 10f;

    [Header("Start")]
    [SerializeField] private float startDuration = 1.2f;

    private Transform t;
    private Vector3 baseScale;
    private float baseY;

    private int currentLane;
    private float[] laneX;
    private Vector3 targetPos;

    private bool moving;
    private bool jumping;
    private bool crashed;

    private float tilt;
    private float jumpProgress;

    private Vector2 swipeStart;
    private bool swiping;

    private ParticleSystem laneFX;
    private ParticleSystem crashFX;
    private ParticleSystem smokeFX;

    private Coroutine jumpRoutine;
    private Coroutine crashRoutine;

    void Start()
    {
        t = transform;
        baseScale = t.localScale;
        baseY = t.position.y;

        SetupLanes();
        CacheParticles();

        if (smokeFX && !smokeFX.isPlaying)
            smokeFX.Play();

        StartCoroutine(StartAnim());
    }

    void SetupLanes()
    {
        float step = (laneBounds.y - laneBounds.x) / laneCount;
        laneX = new float[laneCount + 1];

        for (int i = 0; i <= laneCount; i++)
            laneX[i] = laneBounds.x + i * step;

        currentLane = laneCount / 2;
        targetPos = new Vector3(laneX[currentLane], baseY, 0f);
    }

    void CacheParticles()
    {
        laneFX = transform.Find("LaneChangeFX")?.GetComponent<ParticleSystem>();
        crashFX = transform.Find("CrashFX")?.GetComponent<ParticleSystem>();
        smokeFX = transform.Find("CarSmokeFX")?.GetComponent<ParticleSystem>();

        if (crashFX)
            crashFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void Update()
    {
        if (crashed) return;

        HandleInput();
        Move();
        Animate();
    }

    void HandleInput()
    {
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                swiping = true;
                swipeStart = Mouse.current.position.ReadValue();
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame && swiping)
            {
                ProcessSwipe(Mouse.current.position.ReadValue() - swipeStart);
                swiping = false;
            }
        }

        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                swiping = true;
                swipeStart = touch.position.ReadValue();
            }
            else if (touch.press.wasReleasedThisFrame && swiping)
            {
                ProcessSwipe(touch.position.ReadValue() - swipeStart);
                swiping = false;
            }
        }
    }

    void ProcessSwipe(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) > swipeThreshold && Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            ChangeLane(delta.x < 0 ? -1 : 1);
        }
        else if (Mathf.Abs(delta.y) > swipeThreshold)
        {
            if (delta.y > 0) Jump();
            else LandEarly();
        }
    }

    void ChangeLane(int dir)
    {
        int newLane = currentLane + dir;

        if (newLane < 0 || newLane > laneCount)
        {
            CameraFollow.Instance.TriggerCameraShake(0.2f, 0.4f);
            return;
        }

        currentLane = newLane;
        targetPos.x = laneX[currentLane];

        moving = true;
        tilt = -dir * tiltAngle;

        if (laneFX) laneFX.Play();
        if (smokeFX) smokeFX.Play();

        CameraFollow.Instance.TriggerCameraShake(0.12f, 0.15f);
    }

    void Move()
    {
        if (!moving) return;

        Vector3 pos = t.position;
        pos.x = Mathf.MoveTowards(pos.x, targetPos.x, laneSpeed * Time.deltaTime);
        t.position = pos;

        if (Mathf.Abs(pos.x - targetPos.x) < snapThreshold)
        {
            pos.x = targetPos.x;
            t.position = pos;
            moving = false;
        }
    }

    void Animate()
    {
        Quaternion targetRot = Quaternion.Euler(0, 0, moving ? tilt : 0f);
        t.localRotation = Quaternion.Lerp(t.localRotation, targetRot, Time.deltaTime * tiltSpeed);

        if (jumping)
        {
            Vector3 target = jumpProgress < 0.5f
                ? new Vector3(baseScale.x * 0.9f, baseScale.y * stretch, baseScale.z)
                : new Vector3(baseScale.x * stretch, baseScale.y * squash, baseScale.z);

            t.localScale = Vector3.Lerp(t.localScale, target, Time.deltaTime * scaleSpeed);
        }
        else
        {
            t.localScale = Vector3.Lerp(t.localScale, baseScale, Time.deltaTime * scaleSpeed);
        }
    }

    void Jump()
    {
        if (jumping) return;

        if (jumpRoutine != null)
            StopCoroutine(jumpRoutine);

        jumpRoutine = StartCoroutine(JumpRoutine());
    }

    IEnumerator JumpRoutine()
    {
        jumping = true;
        float tVal = 0f;

        while (tVal < jumpDuration)
        {
            tVal += Time.deltaTime;
            jumpProgress = tVal / jumpDuration;

            float y = Mathf.Sin(jumpProgress * Mathf.PI) * jumpHeight;
            Vector3 pos = t.position;
            pos.y = baseY + y;
            t.position = pos;

            yield return null;
        }

        Vector3 end = t.position;
        end.y = baseY;
        t.position = end;

        jumping = false;
    }

    void LandEarly()
    {
        if (!jumping) return;

        if (jumpRoutine != null)
            StopCoroutine(jumpRoutine);

        Vector3 pos = t.position;
        pos.y = baseY;
        t.position = pos;

        jumping = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (crashed || !other.CompareTag("Traffic")) return;

        crashed = true;

        if (crashRoutine != null)
            StopCoroutine(crashRoutine);

        crashRoutine = StartCoroutine(CrashRoutine());
    }

    IEnumerator CrashRoutine()
    {
        CameraFollow.Instance.TriggerCameraShake(1.1f, 2.2f);

        if (crashFX) crashFX.Play();

        float duration = 1.45f;
        float height = 6.8f;
        float forward = 24f;
        float spin = 780f;

        Vector3 startPos = t.position;
        Quaternion startRot = t.rotation;

        float tVal = 0f;

        while (tVal < duration)
        {
            tVal += Time.deltaTime;
            float p = tVal / duration;

            float y = Mathf.Sin(p * Mathf.PI) * height;
            float z = Mathf.SmoothStep(0f, forward, p);

            Vector3 pos = startPos;
            pos.y += y;
            pos.z += z;

            t.position = pos;
            t.rotation = startRot * Quaternion.Euler(p * spin, 0f, 0f);

            yield return null;
        }

        if (GameManager.Instance)
            GameManager.Instance.SetState(GameState.GameOver);
    }

    IEnumerator StartAnim()
    {
        float startZ = t.position.z;
        float tVal = 0f;

        while (tVal < startDuration)
        {
            tVal += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, tVal / startDuration);

            Vector3 pos = t.position;
            pos.z = Mathf.Lerp(startZ, 0f, p);
            t.position = pos;

            t.localScale = baseScale * Mathf.Lerp(0.95f, 1f, p);

            yield return null;
        }
    }
}