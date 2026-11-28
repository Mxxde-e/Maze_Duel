using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.InputSystem;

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
    [Header("Player names")]
    [SerializeField] private GameObject playerSetupPanel;
    [SerializeField] private TMP_InputField playerOneNameInput;
    [SerializeField] private TMP_InputField playerTwoNameInput;
    [SerializeField] private Button startMatchButton;
    [SerializeField] private TMP_Text playerOneHealthLabel;
    [SerializeField] private TMP_Text playerTwoHealthLabel;
    [Header("Fighter selection")]
    [SerializeField] private FighterLoadout playerOneLoadout;
    [SerializeField] private FighterLoadout playerTwoLoadout;
    [SerializeField] private TMP_Dropdown playerOneFighterDropdown;   // options in this order: Knight, Mage, Heavy
    [SerializeField] private TMP_Dropdown playerTwoFighterDropdown;
    [Header("Pause menu")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;

    public bool IsPaused { get; private set; }
    private float previousTimeScale = 1f;

    private static string playerOneName = "Player 1";
    private static string playerTwoName = "Player 2";
    private static bool skipSetupOnce;
    private bool roundOver;
    private bool matchStarted;
    // Wait one frame after leaving the input field before accepting gameplay keys.
    private int enableGameplayFrame = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession()
    {
        playerOneName = "Player 1";
        playerTwoName = "Player 2";
        skipSetupOnce = false;
        FighterSelection.Reset();
    }

    private void Awake()
    {
        winnerPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (playerSetupPanel != null) playerSetupPanel.SetActive(!skipSetupOnce);
    }

    private void Start()
    {
        if (playerOneHealth != null) { playerOneHealth.onHealthChanged.AddListener(UpdatePlayerOne); playerOneHealth.onDefeated.AddListener(PlayerOneDefeated); UpdatePlayerOne(playerOneHealth.CurrentHealth, playerOneHealth.MaxHealth); }
        if (playerTwoHealth != null) { playerTwoHealth.onHealthChanged.AddListener(UpdatePlayerTwo); playerTwoHealth.onDefeated.AddListener(PlayerTwoDefeated); UpdatePlayerTwo(playerTwoHealth.CurrentHealth, playerTwoHealth.MaxHealth); }
        if (startMatchButton != null) startMatchButton.onClick.AddListener(StartMatch);
        if (resumeButton != null) resumeButton.onClick.AddListener(ResumeMatch);
        if (restartButton != null) restartButton.onClick.AddListener(PlayAgain);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
        UpdateNameLabels();
        SetupFighterSelection();
        SetPlayersEnabled(false);
        if (skipSetupOnce || playerSetupPanel == null)
        {
            skipSetupOnce = false;
            BeginMatch();
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            TogglePause();
        if (enableGameplayFrame >= 0 && Time.frameCount >= enableGameplayFrame)
        {
            enableGameplayFrame = -1;
            if (!roundOver && !IsPaused) SetPlayersEnabled(true);
        }
    }

    public void TogglePause()
    {
        if (!matchStarted || roundOver || pausePanel == null) return;
        if (IsPaused) ResumeMatch();
        else PauseMatch();
    }

    public void PauseMatch()
    {
        if (!matchStarted || roundOver || IsPaused || pausePanel == null) return;
        previousTimeScale = Time.timeScale;
        IsPaused = true;
        enableGameplayFrame = -1;
        SetPlayersEnabled(false);
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        if (resumeButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void ResumeMatch()
    {
        if (!IsPaused) return;
        IsPaused = false;
        Time.timeScale = previousTimeScale;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        enableGameplayFrame = Time.frameCount + 1;
    }

    public void StartMatch()
    {
        if (matchStarted || roundOver) return;
        playerOneName = CleanName(playerOneNameInput != null ? playerOneNameInput.text : "", "Player 1");
        playerTwoName = CleanName(playerTwoNameInput != null ? playerTwoNameInput.text : "", "Player 2");
        UpdateNameLabels();
        BeginMatch();
    }

    private static string CleanName(string value, string fallback)
    {
        value = (value ?? "").Trim();
        value = value.Replace("\n", "").Replace("\r", "").Replace("\t", " ");
        if (string.IsNullOrWhiteSpace(value)) return fallback;
        return value.Length > 16 ? value.Substring(0, 16) : value;
    }

    private void UpdateNameLabels()
    {
        if (playerOneHealthLabel != null) { playerOneHealthLabel.richText = false; playerOneHealthLabel.text = playerOneName + "  HEALTH"; }
        if (playerTwoHealthLabel != null) { playerTwoHealthLabel.richText = false; playerTwoHealthLabel.text = playerTwoName + "  HEALTH"; }
    }

    // ---- Fighter selection ----------------------------------------------------------------
    private void SetupFighterSelection()
    {
        // Show whatever was picked last time (Play Again keeps the picks), or the default knight.
        ApplyFighter(playerOneLoadout, FighterSelection.PlayerOne);
        ApplyFighter(playerTwoLoadout, FighterSelection.PlayerTwo);

        if (playerOneFighterDropdown != null)
        {
            playerOneFighterDropdown.SetValueWithoutNotify((int)FighterSelection.PlayerOne);
            playerOneFighterDropdown.onValueChanged.AddListener(OnPlayerOneFighterChanged);
        }
        if (playerTwoFighterDropdown != null)
        {
            playerTwoFighterDropdown.SetValueWithoutNotify((int)FighterSelection.PlayerTwo);
            playerTwoFighterDropdown.onValueChanged.AddListener(OnPlayerTwoFighterChanged);
        }
    }

    private void OnPlayerOneFighterChanged(int index)
    {
        FighterSelection.PlayerOne = FighterSelection.FromIndex(index);
        ApplyFighter(playerOneLoadout, FighterSelection.PlayerOne);   // the player on screen changes right away
    }

    private void OnPlayerTwoFighterChanged(int index)
    {
        FighterSelection.PlayerTwo = FighterSelection.FromIndex(index);
        ApplyFighter(playerTwoLoadout, FighterSelection.PlayerTwo);
    }

    private static void ApplyFighter(FighterLoadout loadout, FighterType type)
    {
        if (loadout != null) loadout.Apply(type);
    }
    // ---------------------------------------------------------------------------------------

    private void BeginMatch()
    {
        matchStarted = true;
        if (playerOneNameInput != null) playerOneNameInput.DeactivateInputField();
        if (playerTwoNameInput != null) playerTwoNameInput.DeactivateInputField();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        if (playerSetupPanel != null) playerSetupPanel.SetActive(false);
        enableGameplayFrame = Time.frameCount + 1;
    }

    private void SetPlayersEnabled(bool value)
    {
        SetPlayerEnabled(playerOne, value);
        SetPlayerEnabled(playerTwo, value);
    }

    private static void SetPlayerEnabled(PlayerMovement player, bool value)
    {
        if (player == null) return;
        player.SetMovementEnabled(value);
        var attack = player.GetComponent<PlayerAttack>();
        if (attack != null) attack.SetAttackEnabled(value);
        var mage = player.GetComponent<MageAttack>();
        if (mage != null) mage.SetAttackEnabled(value);
    }

    private void OnDestroy()
    {
        if (IsPaused) Time.timeScale = previousTimeScale;
        if (resumeButton != null) resumeButton.onClick.RemoveListener(ResumeMatch);
        if (restartButton != null) restartButton.onClick.RemoveListener(PlayAgain);
        if (quitButton != null) quitButton.onClick.RemoveListener(QuitGame);
        if (startMatchButton != null) startMatchButton.onClick.RemoveListener(StartMatch);
        if (playerOneFighterDropdown != null) playerOneFighterDropdown.onValueChanged.RemoveListener(OnPlayerOneFighterChanged);
        if (playerTwoFighterDropdown != null) playerTwoFighterDropdown.onValueChanged.RemoveListener(OnPlayerTwoFighterChanged);
        if (playerOneHealth != null) { playerOneHealth.onHealthChanged.RemoveListener(UpdatePlayerOne); playerOneHealth.onDefeated.RemoveListener(PlayerOneDefeated); }
        if (playerTwoHealth != null) { playerTwoHealth.onHealthChanged.RemoveListener(UpdatePlayerTwo); playerTwoHealth.onDefeated.RemoveListener(PlayerTwoDefeated); }
    }

    private void UpdatePlayerOne(int current, int max) { if (playerOneHealthFill != null) playerOneHealthFill.fillAmount = max > 0 ? (float)current / max : 0; }
    private void UpdatePlayerTwo(int current, int max) { if (playerTwoHealthFill != null) playerTwoHealthFill.fillAmount = max > 0 ? (float)current / max : 0; }
    private void PlayerOneDefeated() { ShowWinner(2); }
    private void PlayerTwoDefeated() { ShowWinner(1); }

    public void ShowWinner(int winner)
    {
        if (!matchStarted || roundOver || (winner != 1 && winner != 2)) return;
        roundOver = true;
        if (IsPaused) ResumeMatch();
        enableGameplayFrame = -1;
        SetPlayersEnabled(false);
        winnerText.richText = false;
        winnerText.text = (winner == 1 ? playerOneName : playerTwoName) + " WINS!";
        winnerText.color = winner == 1 ? new Color(0.35f, 0.72f, 1f) : new Color(1f, 0.39f, 0.38f);
        winnerPortrait.sprite = winner == 1 ? playerOnePortrait : playerTwoPortrait;
        winnerPanel.SetActive(true);
    }

    public void PlayAgain()
    {
        if (IsPaused) ResumeMatch();
        skipSetupOnce = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        if (IsPaused) ResumeMatch();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}