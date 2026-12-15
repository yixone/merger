using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController: MonoBehaviour {
    [Header("Player globals")]
    [SerializeField] private int score = 0;
    [SerializeField] private int blocksSpawned = 0;
    private int maxScore = 0;

    [Header("Ui")]
    [SerializeField] private Text scoreText;
    private Animator scoreTextAnim;
    [SerializeField] private Text maxScoreText;

    [Header("Ui/Defeat screen")]
    [SerializeField] private GameObject defeatScreen;
    [SerializeField] private Text defeatScoreText;
    [SerializeField] private Button secondChanceButton;

    public bool isDefeated { get; private set; }
    public bool isSecondChanceUsed { get; private set; }

    void Start() {
        Animator scoreAnim = this.scoreText.GetComponent<Animator>();
        if (scoreAnim != null) { 
            this.scoreTextAnim = scoreAnim;
        }

        this.ResetState();
    }

    [ContextMenu("Defeat")]
    public void Defeat() {
        this.isDefeated = true;
        this.SetDefeatUi(true);

        this.TrySaveMaxScore();
    }

    [ContextMenu("RestoreDefeated")]
    public void RestoreDefeated() { 
        if (!this.isDefeated) { return; }

        this.isDefeated = false;
        this.SetDefeatUi(false);
    }

    public void DisableSecondChance() { 
        this.isSecondChanceUsed = true;
        this.secondChanceButton.interactable = false;
    }

    [ContextMenu("ResetMaxScore")]
    private void ResetMaxScore() {
        PlayerPrefs.DeleteKey("player.score.max");
    }

    private void TrySaveMaxScore() {
        if (this.score <= this.maxScore) return;

        PlayerPrefs.SetInt("player.score.max", this.score);

        this.maxScore = this.score;
        this.maxScoreText.text = this.score.ToString();
    }

    private void LoadMaxScore() {
        this.maxScore = PlayerPrefs.GetInt("player.score.max", 0);
        this.maxScoreText.text = this.maxScore.ToString();
    }

    public void AddScore(int score) {
        this.score += score;
        this.scoreText.text = this.score.ToString();

        this.TrySaveMaxScore();
    }

    public void AddScoreForBlock(int level) {
        float c = 1f + ((float)this.blocksSpawned / 35f);

        // Count this as level + 1, because the numbering of levels starts from zero
        float s = (float)((level + 1) * 100) * c;
        s -= s % 50f;
        this.AddScore((int)s);

        this.scoreTextAnim.SetTrigger("Updated");
    }

    public void IncBlocksCounter() {
        this.blocksSpawned++;
    }

    [ContextMenu("ResetState")]
    public void ResetState() {
        this.score = 0;
        this.scoreText.text = this.score.ToString();

        this.isDefeated = false;

        this.LoadMaxScore();
        this.SetDefeatUi(false);

        this.blocksSpawned = 0;

        this.isSecondChanceUsed = false;
        this.secondChanceButton.interactable = true;
    }

    private void SetDefeatUi(bool defeated) {
        this.defeatScreen.SetActive(defeated);
        
        if (defeated) { 
            this.defeatScoreText.text = this.score.ToString();
        }

        this.scoreText.gameObject.SetActive(!defeated);
        this.maxScoreText.gameObject.SetActive(!defeated);
    }
}
