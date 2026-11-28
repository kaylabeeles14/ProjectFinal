using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public int score = 0;
    public TextMeshProUGUI scoreText;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this; 
        } 
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score: " + score);

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
