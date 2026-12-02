using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int score = 0;

    [SerializeField] private Text scoreText;

    [SerializeField] private Transform bound;

    public ThemeData theme;

    public bool isDefeated { get; private set; }

    [Header("Defeat screen")]
    [SerializeField] private GameObject defeatScreen;
    [SerializeField] private Text defeatScoreText;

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
        this.isDefeated = true;

        this.defeatScreen.SetActive(true);
        this.defeatScoreText.text = this.score.ToString();
    }
}
