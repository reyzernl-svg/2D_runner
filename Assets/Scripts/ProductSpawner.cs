using UnityEngine;
using UnityEngine.SceneManagement;

public class ProductSpawner : MonoBehaviour
{
    public GameObject productPrefab;
    public Transform spawnPoint;

    public int lives = 3;
    public int score = 0;

    public SurfaceEffector2D conveyorBelt;
    public float speedStep = 0.5f;

    void Start()
    {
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
            if (conveyorBelt != null)
            {
                conveyorBelt.speed += speedStep;
            }
            Debug.Log("Очки: " + score + " | Скорость: " + conveyorBelt.speed);
        }
        else
        {
            lives--;
            Debug.Log("Ошибка! Жизней осталось: " + lives);

            if (lives <= 0)
            {
                Debug.Log("Игра окончена!");
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }
        }

        SpawnProduct();
    }
}
