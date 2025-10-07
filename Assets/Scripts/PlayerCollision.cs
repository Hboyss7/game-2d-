using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private AudioManager audioManager;
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Destroy(collision.gameObject);
            audioManager.PlayItemSound();
            gameManager.AddScore(10);
            
        }
        else if (collision.CompareTag("Trap"))
        {
            gameManager.GameOver();

        }
        else if (collision.CompareTag("Enermy"))
        {
            gameManager.GameOver();

        }
        else if (collision.CompareTag("Cup"))
        {
            Destroy(collision.gameObject);
            gameManager.GameWin();

        }
    }
}
