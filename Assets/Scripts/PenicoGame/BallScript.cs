using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField] private int scoreValue = 100;

    public int GetScoreValue()
    {
        return scoreValue;
    }
}
