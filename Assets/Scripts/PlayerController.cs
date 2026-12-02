using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int score = 0;

    [SerializeField] private Text scoreText;

    [SerializeField] private Transform bound;

    public ThemeData theme;

    public bool isDefeated { get; private set; }

    public void AddScore(int score)
    {
        this.score += score;

        scoreText.text = this.score.ToString();
    }
    
    public float upperBound
    {
        get
        {
            return this.bound.position.y;
        }
    }

    public void Defeat()
    {
        Debug.LogError("DEFEATED!");
        this.isDefeated = true;
    }
}
