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

    void Start()
    {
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
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
}
