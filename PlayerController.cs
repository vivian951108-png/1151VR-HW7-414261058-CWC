using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float xLimit = 7f;

    [Header("Game Director")]
    public GameDirector director;

    void Update()
    {
        if (director != null && director.IsGameOver)
            return;

        float horizontal = Input.GetAxisRaw("Horizontal");

        Vector3 pos = transform.position;

        pos.x += horizontal * moveSpeed * Time.deltaTime;

        pos.x = Mathf.Clamp(pos.x, -xLimit, xLimit);

        transform.position = pos;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (director == null || director.IsGameOver)
            return;

        FallingCoin coin = other.GetComponent<FallingCoin>();

        if (coin != null)
        {
            director.AddMoney(coin.value);

            other.enabled = false;

            Destroy(coin.gameObject);
        }
    }
}