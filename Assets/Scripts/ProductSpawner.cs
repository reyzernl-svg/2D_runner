using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ProductSpawner : MonoBehaviour
{
    public GameObject productPrefab;
    public Transform spawnPoint;

    public int lives = 3;
    public int score = 0;

    public SurfaceEffector2D conveyorBelt;
    public float speedStep = 0.5f;

    public TMP_Text statsText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        UpdateUI();
        SpawnProduct();
    }

    public void SpawnProduct()
    {
        Instantiate(productPrefab, spawnPoint.position, Quaternion.identity);
    }

    public void OnProductDelivered(bool isCorrect)
    {
        if (isCorrect)
        {
            score++;
            conveyorBelt.speed += speedStep;
        }
        else
        {
            lives--;

            if (lives <= 0)
            {
                lives = 0;
                UpdateUI();
                ShowGameOver();
                return;
            }
        }

        UpdateUI();
        SpawnProduct();
    }

    void UpdateUI()
    {
        statsText.text = "Очки: " + score + "\nЖизни: " + lives;
    }

    void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Игра окончена!\nВаш счёт: " + score;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
