using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int score = 0;

    public void AddScore(int score)
    {
        this.score += score;
    }
    
}
