using UnityEngine;

public class ScoreComponent3D : MonoBehaviour
{
    public int score = 0;

    public void AddScore(int amount)
    {
        score += amount;
        // You can also add UI updates here
        Debug.Log("Score: " + score);
    }
}
