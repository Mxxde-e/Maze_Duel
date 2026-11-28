using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FighterSelection : MonoBehaviour
{
    [System.Serializable]
    public class PlayerChoice
    {
        public GameObject knightVisual;
        public GameObject mageVisual;
        public PlayerAttack swordAttack;
        public MageAttack mageAttack;
        public Sprite knightPortrait;
        public Sprite magePortrait;
        public Image preview;
        public Button knightButton;
        public Button mageButton;
        public TMP_Text description;
        public TMP_Text setupControls;
        public TMP_Text pauseAttack;
        public TMP_Text pauseShield;
    }

    [SerializeField] private PlayerChoice[] players;
    [SerializeField] private TMP_Text hudControls;
    private static readonly bool[] mageSelected = new bool[2];
    private bool locked;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetChoices() { mageSelected[0] = mageSelected[1] = false; }

    private void Awake()
    {
        for (int i = 0; i < players.Length; i++)
        {
            int index = i;
            players[i].knightButton.onClick.AddListener(() => SelectFighter(index, false));
            players[i].mageButton.onClick.AddListener(() => SelectFighter(index, true));
            Apply(i);
        }
    }

    public void SelectFighter(int playerIndex, bool mage)
    {
        if (locked || playerIndex < 0 || playerIndex >= players.Length) return;
        mageSelected[playerIndex] = mage;
        Apply(playerIndex);
    }

    public void LockChoices() { locked = true; }

    public Sprite SelectedPortrait(int playerIndex)
    {
        var p = players[playerIndex];
        return mageSelected[playerIndex] ? p.magePortrait : p.knightPortrait;
    }

    private void Apply(int i)
    {
        var p = players[i];
        bool mage = mageSelected[i];
        p.knightVisual.SetActive(!mage);
        p.mageVisual.SetActive(mage);
        p.swordAttack.enabled = !mage;
        p.mageAttack.enabled = mage;
        p.preview.sprite = SelectedPortrait(i);
        p.preview.preserveAspect = true;
        p.knightButton.image.color = mage ? new Color(.15f,.18f,.23f) : new Color(1f,.84f,.57f);
        p.mageButton.image.color = mage ? new Color(1f,.84f,.57f) : new Color(.15f,.18f,.23f);
        p.knightButton.GetComponentInChildren<TMP_Text>(true).color = mage ? Color.white : new Color(.1f,.08f,.06f);
        p.mageButton.GetComponentInChildren<TMP_Text>(true).color = mage ? new Color(.1f,.08f,.06f) : Color.white;
        p.description.text = mage ? "MAGE  /  Fireballs - no shield" : "KNIGHT  /  Sword + shield";
        p.setupControls.text = i == 0
            ? (mage ? "WASD Move / T Cast" : "WASD Move / T Attack / Y Shield")
            : (mage ? "Arrows Move / , Cast" : "Arrows Move / , Attack / . Shield");
        p.pauseAttack.text = i == 0 ? (mage ? "T (Cast)" : "T") : (mage ? "Comma (Cast)" : "Comma ( , )");
        p.pauseShield.text = mage ? "None" : (i == 0 ? "Y" : "Period ( . )");
        hudControls.text = "<color=#59B8FF>P1</color> WASD / T " + (mageSelected[0] ? "Cast" : "Attack / Y Shield")
            + "     <color=#FF6464>P2</color> Arrows / , " + (mageSelected[1] ? "Cast" : "Attack / . Shield") + "     Esc Pause";
    }
}

