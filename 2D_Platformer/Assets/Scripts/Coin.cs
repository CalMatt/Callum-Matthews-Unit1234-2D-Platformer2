using UnityEngine;

public class Coin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int m_Value = 1; //coins value

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //only trigger if player touches the coin
        if (collision.CompareTag("Player"))
        {
            //adds points to ScoreManager
            ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
            if (scoreManager != null)
            {
                scoreManager.AddScore(m_Value);
            }
            //coin disapears after touched by player. Collecting it.
            Destroy(gameObject);
        }
    }
}
