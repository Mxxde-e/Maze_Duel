using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class MazeRoundManager : MonoBehaviour
{
    [SerializeField] private GameObject winnerPanel;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private Image winnerPortrait;
    [SerializeField] private Sprite playerOnePortrait;
    [SerializeField] private Sprite playerTwoPortrait;
    [SerializeField] private PlayerMovement playerOne;
    [SerializeField] private PlayerMovement playerTwo;
    private bool roundOver;

    private void Awake() { winnerPanel.SetActive(false); }

    // Integration point: call ShowWinner(1) or ShowWinner(2) when health reaches zero.
    public void ShowWinner(int winner)
    {
        if (roundOver || (winner != 1 && winner != 2)) return;
        roundOver = true;
        if (playerOne != null) playerOne.SetMovementEnabled(false);
        if (playerTwo != null) playerTwo.SetMovementEnabled(false);
        winnerText.text = "PLAYER " + winner + " WINS!";
        winnerText.color = winner == 1 ? new Color(0.35f, 0.72f, 1f) : new Color(1f, 0.39f, 0.38f);
        winnerPortrait.sprite = winner == 1 ? playerOnePortrait : playerTwoPortrait;
        winnerPanel.SetActive(true);
    }

    public void PlayAgain() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
}
