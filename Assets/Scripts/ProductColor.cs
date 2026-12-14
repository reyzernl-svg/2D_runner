using UnityEngine;

public class ProductColor : MonoBehaviour
{
    public bool isRed;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (Random.Range(0, 2) == 0)
        {
            isRed = true;
            spriteRenderer.color = Color.red;
        }
        else
        {
            isRed = false;
            spriteRenderer.color = Color.blue;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("RedBox"))
        {
            CheckBox(isRed);
        }
        else if (collision.CompareTag("BlueBox"))
        {
            CheckBox(!isRed);
        }
    }

    private void CheckBox(bool correct)
    {
        if (correct)
        {
            Debug.Log("Товар попал в нужную коробку!");
        }
        else
        {
            Debug.Log("Не тот цвет коробки!");
        }

        Destroy(gameObject);
    }
}
