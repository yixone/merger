using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Player globals")]
    [SerializeField] private int score = 0;
    public ThemeData theme;

    [Header("Ui")]
    [SerializeField] private Text scoreText;

    [Header("Ui/Defeat screen")]
    [SerializeField] private GameObject defeatScreen;
    [SerializeField] private Text defeatScoreText;

    [Header("Map")]
    [SerializeField] private Transform bound;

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
        this.isDefeated = true;

        this.defeatScreen.SetActive(true);
        this.defeatScoreText.text = this.score.ToString();

        this.scoreText.gameObject.SetActive(false);
    }
}
