using UnityEngine;

public class TrafficVehicle : MonoBehaviour
{
    public float speed;
    public float detectionDistance = 10f;

    private int lane;
    private TrafficSpawner spawner;

    private bool changingLane;
    private float laneProgress;
    private float startX;
    private float targetX;

    private float nextCheckTime;

    private Transform t;

    void Awake()
    {
        t = transform;
    }

    public void Init(int laneIndex, TrafficSpawner owner, float assignedSpeed)
    {
        lane = laneIndex;
        spawner = owner;
        speed = assignedSpeed;

        changingLane = false;
        laneProgress = 0f;

        nextCheckTime = Time.time + Random.Range(0f, 0.2f);

        t.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    void Update()
    {
        Move();

        if (!changingLane && Time.time >= nextCheckTime)
        {
            CheckFront();
            nextCheckTime = Time.time + 0.2f;
        }

        if (changingLane)
            UpdateLaneChange();
    }

    void Move()
    {
        if (!MovingBody.Instance) return;

        float worldSpeed = MovingBody.Instance.CurrentSpeed;
        float relative = worldSpeed - speed;

        if (Mathf.Abs(relative) < 2f)
            relative = 2f * Mathf.Sign(relative == 0 ? 1 : relative);

        t.position -= Vector3.forward * relative * Time.deltaTime;
    }

    void CheckFront()
    {
        Ray ray = new Ray(t.position, Vector3.back);

        if (Physics.Raycast(ray, out RaycastHit hit, detectionDistance))
        {
            if (hit.collider.CompareTag("Traffic"))
                TryChangeLane();
        }
    }

    void TryChangeLane()
    {
        int left = lane - 1;
        int right = lane + 1;

        int chosen = -1;

        if (Random.value > 0.5f)
        {
            if (spawner.IsLaneFree(left)) chosen = left;
            else if (spawner.IsLaneFree(right)) chosen = right;
        }
        else
        {
            if (spawner.IsLaneFree(right)) chosen = right;
            else if (spawner.IsLaneFree(left)) chosen = left;
        }

        if (chosen == -1) return;

        changingLane = true;
        laneProgress = 0f;

        startX = t.position.x;
        targetX = spawner.GetLaneX(chosen);

        lane = chosen;
    }

    void UpdateLaneChange()
    {
        laneProgress += Time.deltaTime * 3f;

        if (laneProgress >= 1f)
        {
            laneProgress = 1f;
            changingLane = false;
        }

        float x = Mathf.Lerp(startX, targetX, laneProgress);

        Vector3 pos = t.position;
        pos.x = x;
        t.position = pos;
    }
}