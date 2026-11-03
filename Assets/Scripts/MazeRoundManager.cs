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
    [SerializeField] private Health playerOneHealth;
    [SerializeField] private Health playerTwoHealth;
    [SerializeField] private Image playerOneHealthFill;
    [SerializeField] private Image playerTwoHealthFill;
    private bool roundOver;

    private void Awake() { winnerPanel.SetActive(false); }

    private void Start()
    {
        if (playerOneHealth != null) { playerOneHealth.onHealthChanged.AddListener(UpdatePlayerOne); playerOneHealth.onDefeated.AddListener(PlayerOneDefeated); UpdatePlayerOne(playerOneHealth.CurrentHealth, playerOneHealth.MaxHealth); }
        if (playerTwoHealth != null) { playerTwoHealth.onHealthChanged.AddListener(UpdatePlayerTwo); playerTwoHealth.onDefeated.AddListener(PlayerTwoDefeated); UpdatePlayerTwo(playerTwoHealth.CurrentHealth, playerTwoHealth.MaxHealth); }
    }
    private void OnDestroy()
    {
        if (playerOneHealth != null) { playerOneHealth.onHealthChanged.RemoveListener(UpdatePlayerOne); playerOneHealth.onDefeated.RemoveListener(PlayerOneDefeated); }
        if (playerTwoHealth != null) { playerTwoHealth.onHealthChanged.RemoveListener(UpdatePlayerTwo); playerTwoHealth.onDefeated.RemoveListener(PlayerTwoDefeated); }
    }
    private void UpdatePlayerOne(int current, int max) { if (playerOneHealthFill != null) playerOneHealthFill.fillAmount = max > 0 ? (float)current / max : 0; }
    private void UpdatePlayerTwo(int current, int max) { if (playerTwoHealthFill != null) playerTwoHealthFill.fillAmount = max > 0 ? (float)current / max : 0; }
    private void PlayerOneDefeated() { ShowWinner(2); }
    private void PlayerTwoDefeated() { ShowWinner(1); }

    // Integration point: call ShowWinner(1) or ShowWinner(2) when health reaches zero.
    public void ShowWinner(int winner)
    {
        if (roundOver || (winner != 1 && winner != 2)) return;
        roundOver = true;
        if (playerOne != null) playerOne.SetMovementEnabled(false);
        if (playerTwo != null) playerTwo.SetMovementEnabled(false);
        if (playerOne != null) { var attack = playerOne.GetComponent<PlayerAttack>(); if (attack != null) attack.SetAttackEnabled(false); }
        if (playerTwo != null) { var attack = playerTwo.GetComponent<PlayerAttack>(); if (attack != null) attack.SetAttackEnabled(false); }
        winnerText.text = "PLAYER " + winner + " WINS!";
        winnerText.color = winner == 1 ? new Color(0.35f, 0.72f, 1f) : new Color(1f, 0.39f, 0.38f);
        winnerPortrait.sprite = winner == 1 ? playerOnePortrait : playerTwoPortrait;
        winnerPanel.SetActive(true);
    }

    public void PlayAgain() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
}

