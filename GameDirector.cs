using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("Game UI")]
    public TMP_Text moneyText;
    public TMP_Text timerText;

    [Header("Result UI")]
    public GameObject resultPanel;
    public TMP_Text finalMoneyText;

    [Header("Audio")]
    public AudioSource resultMusic;
    public AudioSource gameMusic;

    [Header("Game Settings")]
    public float gameTime = 60f;

    private int money = 0;
    private float remainingTime;

    public bool IsGameOver = false;

    void Start()
    {
        // 初始化遊戲
        Time.timeScale = 1f;
        AudioListener.pause = false;

        money = 0;
        remainingTime = gameTime;
        IsGameOver = false;

        // 隱藏結算畫面
        if (resultPanel != null)
            resultPanel.SetActive(false);

        // 初始化結算音樂
        if (resultMusic != null)
        {
            resultMusic.Stop();
            resultMusic.playOnAwake = false;
            resultMusic.ignoreListenerPause = true;
            resultMusic.mute = false;
            resultMusic.volume = 1f;
            resultMusic.pitch = 1f;
            resultMusic.spatialBlend = 0f;
        }

        // 播放遊戲背景音樂
        if (gameMusic != null)
        {
            gameMusic.Play();
        }

        UpdateUI();
    }

    void Update()
    {
        if (IsGameOver)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateUI();
            EndGame();
            return;
        }

        UpdateUI();
    }

    // 增加金錢
    public void AddMoney(int amount)
    {
        if (IsGameOver)
            return;

        money += amount;
        UpdateUI();
    }

    // 更新遊戲 UI
    void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text =
                "Money: $" + money.ToString("N0");
        }

        if (timerText != null)
        {
            timerText.text =
                "Time: " + Mathf.CeilToInt(remainingTime);
        }
    }

    // 遊戲結束
    void EndGame()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;

        // 顯示最終金額
        if (finalMoneyText != null)
        {
            finalMoneyText.text =
                "Total Money: $" + money.ToString("N0");
        }

        // 開啟結算畫面
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }

        // 停止遊戲背景音樂
        if (gameMusic != null)
        {
            gameMusic.Stop();
        }

        // 播放結算音樂
        PlayResultMusic();

        // 停止遊戲
        Time.timeScale = 0f;

        Debug.Log("Game Over! Total Money: $" + money);
    }

    // 結算音樂
    void PlayResultMusic()
    {
        if (resultMusic == null)
        {
            Debug.LogError("Result Music 尚未指定！");
            return;
        }

        if (!resultMusic.gameObject.activeInHierarchy)
        {
            Debug.LogError("Audio Source 所在物件未啟用！");
            return;
        }

        if (resultMusic.clip == null)
        {
            Debug.LogError("Audio Source 尚未放入音樂！");
            return;
        }

        AudioListener.pause = false;

        resultMusic.enabled = true;
        resultMusic.ignoreListenerPause = true;
        resultMusic.mute = false;
        resultMusic.volume = 1f;
        resultMusic.pitch = 1f;
        resultMusic.spatialBlend = 0f;

        resultMusic.Stop();
        resultMusic.Play();

        Debug.Log("Playing Result Music: " +
                  resultMusic.clip.name);
    }

    // 重新開始遊戲
    public void RestartGame()
    {
        Debug.Log("Restart Game!");

        if (resultMusic != null)
        {
            resultMusic.Stop();
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}