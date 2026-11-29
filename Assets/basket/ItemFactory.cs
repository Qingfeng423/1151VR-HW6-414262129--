using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    [Header("Prefab 設定")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("難度與生成參數（可調整）")]
    public float interval = 1.2f;                 // 產生間隔（秒）
    public float speed = 5f;                    // 掉落速度
    [Range(0f, 1f)]
    public float bombRate = 0.3f;               // 炸彈機率（0.3 = 30%）

    [Header("隨機生成範圍（九宮格上方）")]
    public float spawnHeight = 8f;
    public Vector3 gridCenter = Vector3.zero;
    public float rangeX = 3f;
    public float rangeZ = 3f;

    public GameDirector director;
    private float timer = 0f;

    void Update()
    {
        if (director != null && director.IsGameOver) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    void SpawnItem()
    {
        if (applePrefab == null || bombPrefab == null) return;

        float randX = gridCenter.x + Random.Range(-rangeX, rangeX);
        float randZ = gridCenter.z + Random.Range(-rangeZ, rangeZ);
        Vector3 spawnPos = new Vector3(randX, spawnHeight, randZ);

        bool spawnBomb = Random.value < bombRate;
        GameObject prefabToSpawn = spawnBomb ? bombPrefab : applePrefab;

        GameObject obj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        FallingItem falling = obj.GetComponent<FallingItem>();
        if (falling != null)
        {
            falling.fallSpeed = speed;
        }
    }
}