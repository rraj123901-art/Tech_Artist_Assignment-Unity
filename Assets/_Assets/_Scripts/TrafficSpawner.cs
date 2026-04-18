using UnityEngine;
using System.Collections.Generic;

public class TrafficSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] vehicles;

    [Header("Lanes")]
    [SerializeField] private Transform[] lanes;
    [SerializeField] private Transform player;

    [Header("Spawn")]
    [SerializeField] private float spawnDistance = 18f;
    [SerializeField] private float spawnInterval = 0.9f;

    [Header("Limits")]
    [SerializeField] private int maxVehicles = 8;
    [SerializeField] private float minLaneGap = 15f;
    [SerializeField] private float minGlobalGap = 14f;

    [Header("Pool")]
    [SerializeField] private int poolSize = 12;

    private List<GameObject> active = new List<GameObject>();
    private Queue<GameObject> pool = new Queue<GameObject>();

    private float timer;

    void Start()
    {
        Prewarm();
    }

    void Prewarm()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var obj = Instantiate(vehicles[i % vehicles.Length]);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    void Update()
    {
        if (!MovingBody.Instance || !player) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            TrySpawn();
            timer = 0f;
        }

        Cleanup();
    }

    void TrySpawn()
    {
        if (active.Count >= maxVehicles) return;

        int lane = Random.Range(0, lanes.Length);

        if (!IsLaneFree(lane) || !IsAreaClear()) return;

        Spawn(lane);
    }

    void Spawn(int lane)
    {
        float z = player.position.z + spawnDistance;

        GameObject obj = pool.Count > 0 ? pool.Dequeue() : null;
        if (!obj) return;

        obj.SetActive(true);

        obj.transform.position = new Vector3(lanes[lane].position.x, 0f, z);
        obj.tag = "Traffic";

        float playerSpeed = MovingBody.Instance.CurrentSpeed;
        float speed = GetSpeed(playerSpeed);

        var vehicle = obj.GetComponent<TrafficVehicle>();
        vehicle.Init(lane, this, speed);

        active.Add(obj);
    }

    float GetSpeed(float playerSpeed)
    {
        float r = Random.value;

        if (r < 0.6f) return playerSpeed * Random.Range(0.5f, 0.75f);
        if (r < 0.9f) return playerSpeed * Random.Range(0.75f, 0.95f);

        return playerSpeed * Random.Range(1.2f, 1.4f);
    }

    public bool IsLaneFree(int lane)
    {
        if (lane < 0 || lane >= lanes.Length) return false;

        float x = lanes[lane].position.x;
        float z = player.position.z + spawnDistance;

        foreach (var v in active)
        {
            if (!v) continue;

            if (Mathf.Abs(v.transform.position.x - x) < 0.5f &&
                Mathf.Abs(v.transform.position.z - z) < minLaneGap)
                return false;
        }

        return true;
    }

    bool IsAreaClear()
    {
        float z = player.position.z + spawnDistance;

        foreach (var v in active)
        {
            if (!v) continue;

            if (Mathf.Abs(v.transform.position.z - z) < minGlobalGap)
                return false;
        }

        return true;
    }

    public float GetLaneX(int lane)
    {
        return lanes[lane].position.x;
    }

    void Cleanup()
    {
        float playerZ = player.position.z;

        for (int i = active.Count - 1; i >= 0; i--)
        {
            var obj = active[i];

            if (!obj)
            {
                active.RemoveAt(i);
                continue;
            }

            if (obj.transform.position.z < playerZ - 8f)
            {
                obj.SetActive(false);
                pool.Enqueue(obj);
                active.RemoveAt(i);
            }
        }
    }
}