using UnityEngine;

public class FallingCoin : MonoBehaviour
{
    [Header("Coin Settings")]
    public int value = 10;

    [Header("Movement Settings")]
    public float speed = 4f;
    public float rotateSpeed = 180f;

    [Header("Destroy Settings")]
    public float destroyY = -6f;

    void Update()
    {
        // 硬幣向下掉落
        transform.Translate(
            Vector3.down * speed * Time.deltaTime,
            Space.World
        );

        // 硬幣旋轉
        transform.Rotate(
            0f,
            rotateSpeed * Time.deltaTime,
            0f,
            Space.World
        );

        // 掉出畫面後銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}