using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Player globals")]
    [SerializeField] private int score = 0;
    private int maxScore = 0;
    public ThemeData theme;

    [Header("Ui")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text maxScoreText;

    [Header("Ui/Defeat screen")]
    [SerializeField] private GameObject defeatScreen;
    [SerializeField] private Text defeatScoreText;

    [Header("Map")]
    [SerializeField] private Transform bound;
    [SerializeField] public Transform blocksRoot;

    public bool isDefeated { get; private set; }

    void Start()
    {
        this.defeatScreen.SetActive(false);

        this.maxScore = PlayerPrefs.GetInt("player.score.max", 0);
        this.maxScoreText.text = this.maxScore.ToString();
    }

    public void AddScore(int score)
    {
        this.score += score;

        this.scoreText.text = this.score.ToString();

        if (this.maxScore < this.score)
        {
            this.TrySaveMaxScore();
        }
    }
    
    public float upperBound
    {
        get
        {
            return this.bound.position.y;
        }
    }

    [ContextMenu("call_defeat")]
    public void Defeat()
    {
        this.isDefeated = true;

        this.defeatScreen.SetActive(true);
        this.defeatScoreText.text = this.score.ToString();

        this.scoreText.gameObject.SetActive(false);
        this.maxScoreText.gameObject.SetActive(false);

        this.TrySaveMaxScore();
    }

    [ContextMenu("reset_max_score")]
    private void ResetMaxScore()
    {
        PlayerPrefs.DeleteKey("player.score.max");
    }

    private void TrySaveMaxScore()
    {
        if (this.score <= this.maxScore) return;

        PlayerPrefs.SetInt("player.score.max", this.score);
        this.maxScore = this.score;
        this.maxScoreText.text = this.score.ToString();
    }
}
