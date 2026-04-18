using UnityEngine;
using System.Collections.Generic;

public class CollectibleSpawner : MonoBehaviour
{
    public static CollectibleSpawner Instance;

    [Header("Prefabs")]
    [SerializeField] private CollectibleItem coinPrefab;
    [SerializeField] private GameObject collectFXPrefab;

    [Header("Lane")]
    [SerializeField] private float laneOffset = 2f;

    [Header("Spawn")]
    [SerializeField] private float spawnDistance = 40f;
    [SerializeField] private float spacing = 2f;
    [SerializeField] private float spawnInterval = 1.5f;

    [Header("Pool")]
    [SerializeField] private int coinPoolSize = 50;
    [SerializeField] private int fxPoolSize = 10;

    private Queue<CollectibleItem> coinPool = new Queue<CollectibleItem>();
    private Queue<GameObject> fxPool = new Queue<GameObject>();

    private float timer;
    private float speed;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CreatePools();
    }

    void Update()
    {
        speed = MovingBody.Instance ? MovingBody.Instance.CurrentSpeed : 10f;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnPattern();
            timer = 0f;
        }
    }

    void CreatePools()
    {
        for (int i = 0; i < coinPoolSize; i++)
        {
            var coin = Instantiate(coinPrefab);
            coin.gameObject.SetActive(false);
            coinPool.Enqueue(coin);
        }

        for (int i = 0; i < fxPoolSize; i++)
        {
            var fx = Instantiate(collectFXPrefab);
            fx.SetActive(false);
            fxPool.Enqueue(fx);
        }
    }

    void SpawnPattern()
    {
        int type = Random.Range(0, 3);

        if (type == 0) SpawnLine();
        else if (type == 1) SpawnZigZag();
        else SpawnArc();
    }

    void SpawnLine()
    {
        int lane = Random.Range(-1, 2);

        for (int i = 0; i < 5; i++)
            SpawnCoin(new Vector3(lane * laneOffset, 1f, spawnDistance + i * spacing));
    }

    void SpawnZigZag()
    {
        int[] pattern = { -1, 0, 1, 0, -1, 0 };

        for (int i = 0; i < pattern.Length; i++)
            SpawnCoin(new Vector3(pattern[i] * laneOffset, 1f, spawnDistance + i * spacing));
    }

    void SpawnArc()
    {
        for (int i = 0; i < 5; i++)
        {
            float t = i / 4f;
            float y = Mathf.Sin(t * Mathf.PI) * 1.5f;

            SpawnCoin(new Vector3(0f, 1f + y, spawnDistance + i * spacing));
        }
    }

    void SpawnCoin(Vector3 pos)
    {
        if (coinPool.Count == 0) return; // no fallback instantiate

        var coin = coinPool.Dequeue();
        coin.transform.position = pos;
        coin.gameObject.SetActive(true);

        coin.Init(speed, this);
    }

    public void ReturnCoin(CollectibleItem coin)
    {
        coin.gameObject.SetActive(false);
        coinPool.Enqueue(coin);
    }

    public void PlayCollectFX(Vector3 pos)
    {
        if (fxPool.Count == 0) return;

        var fx = fxPool.Dequeue();
        fx.transform.position = pos;
        fx.SetActive(true);

        StartCoroutine(ReturnFX(fx, 1f));
    }

    System.Collections.IEnumerator ReturnFX(GameObject fx, float delay)
    {
        yield return new WaitForSeconds(delay);
        fx.SetActive(false);
        fxPool.Enqueue(fx);
    }
}