using UnityEngine;

public class PenicoScript : MonoBehaviour
{
    [SerializeField] private GameUI gameUI;

    private int itemsPlaced = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball"))
            return;

        BallScript ball = other.GetComponent<BallScript>();

        if (ball == null)
            return;

        itemsPlaced++;

        if (gameUI != null)
        {
            gameUI.UpdateBallsPlaced(itemsPlaced);
            gameUI.AddScore(ball.GetScoreValue());
        }

        Destroy(ball.gameObject);
    }
}