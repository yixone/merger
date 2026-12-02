using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int score = 0;

    [SerializeField] private Text scoreText;

    public void AddScore(int score)
    {
        this.score += score;

        scoreText.text = this.score.ToString();
    }
    
}
