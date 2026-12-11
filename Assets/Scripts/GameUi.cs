using UnityEngine;
using UnityEngine.UI;

public class GameUi: MonoBehaviour {
    [Header("Game")]
    [SerializeField] private GameMap map;

    [Header("Ui/Main")]
    [SerializeField] private Text defeatText;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text restartBtnText;
    [SerializeField] private Text secondChanceBtnText;

    void Start() {
        LanguageData lang = this.map.lang;

        this.defeatText.text = lang.defeat;
        this.scoreText.text = lang.score;
        this.restartBtnText.text = lang.restart;
        this.secondChanceBtnText.text = lang.secondChance + "\n" + "(" + lang.ad + ")";
    }
}
