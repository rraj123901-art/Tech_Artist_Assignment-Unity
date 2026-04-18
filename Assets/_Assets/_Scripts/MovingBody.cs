using UnityEngine;
using UnityEngine.InputSystem;

public class MovingBody : MonoBehaviour
{
    public static MovingBody Instance;

    [SerializeField] private float speed = 10f;
    [SerializeField] private float boostMultiplier = 1.5f;
    [SerializeField] private float boostDuration = 1.8f;

    [SerializeField] private float doubleTapTime = 0.3f;

    [Header("Acceleration Settings")]
    [SerializeField] private float acceleration = 1.5f;
    [SerializeField] private float maxSpeed = 25f;

    private float baseSpeed;
    private float boostEndTime;

    private float lastTapTime = -1f;

    public float CurrentSpeed { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        baseSpeed = speed;
    }

    private void Update()
    {
        HandleInput();

        // Increase speed gradually
        baseSpeed += acceleration * Time.deltaTime;
        baseSpeed = Mathf.Clamp(baseSpeed, speed, maxSpeed);

        CurrentSpeed = (Time.time < boostEndTime)
            ? baseSpeed * boostMultiplier
            : baseSpeed;

        transform.position -= Vector3.forward * CurrentSpeed * Time.deltaTime;
    }

    private void HandleInput()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            DetectDoubleTap();
        }

        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                DetectDoubleTap();
            }
        }
    }

    private void DetectDoubleTap()
    {
        if (Time.time - lastTapTime <= doubleTapTime)
        {
            ActivateBoost();
            lastTapTime = -1f;
        }
        else
        {
            lastTapTime = Time.time;
        }
    }

    public void ActivateBoost()
    {
        boostEndTime = Time.time + boostDuration;
    }
}