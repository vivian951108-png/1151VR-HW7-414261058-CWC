using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;

    [Header("Spawn Settings")]
    public float interval = 0.8f;
    public float speed = 4f;

    public float xMin = -7f;
    public float xMax = 7f;
    public float spawnY = 6f;

    [Header("Spawn Rate")]
    public float goldRate = 10f;
    public float silverRate = 30f;
    public float copperRate = 60f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        // 隨機生成位置
        float randomX = Random.Range(xMin, xMax);

        Vector3 spawnPosition = new Vector3(
            randomX,
            spawnY,
            0f
        );

        // 隨機選擇硬幣
        GameObject selectedPrefab = SelectCoin();

        if (selectedPrefab == null)
            return;

        // 生成硬幣，保留原本模型旋轉角度
        GameObject newCoin = Instantiate(
            selectedPrefab,
            spawnPosition,
            selectedPrefab.transform.rotation
        );

        // 設定掉落速度
        FallingCoin coin =
            newCoin.GetComponent<FallingCoin>();

        if (coin != null)
        {
            coin.speed = speed;
        }
    }

    GameObject SelectCoin()
    {
        float totalRate =
            goldRate + silverRate + copperRate;

        if (totalRate <= 0f)
            return null;

        float randomValue = Random.Range(0f, totalRate);

        if (randomValue < goldRate)
        {
            return goldPrefab;
        }

        randomValue -= goldRate;

        if (randomValue < silverRate)
        {
            return silverPrefab;
        }

        return copperPrefab;
    }
}