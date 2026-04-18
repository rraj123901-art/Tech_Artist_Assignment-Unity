using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int value = 1;
    [SerializeField] private float rotateSpeed = 180f;

    private float moveSpeed;
    private Transform t;

    private CollectibleSpawner spawner;

    void Awake()
    {
        t = transform;
    }

    public void Init(float speed, CollectibleSpawner owner)
    {
        moveSpeed = speed;
        spawner = owner;
    }

    void Update()
    {
        t.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
        t.position -= Vector3.forward * moveSpeed * Time.deltaTime;

        if (t.position.z < -8f)
            ReturnToPool();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance)
            GameManager.Instance.AddCollectible(value);

        spawner.PlayCollectFX(t.position);
        ReturnToPool();
    }

    void ReturnToPool()
    {
        spawner.ReturnCoin(this);
    }
}