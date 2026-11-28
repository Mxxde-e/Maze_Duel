using UnityEngine;
using UnityEngine.UI;
using TMPro;

// One menu controller; FighterLoadout owns each fighter's visuals and combat stats.
public class FighterSelection : MonoBehaviour
{
    [System.Serializable]
    public class PlayerChoice
    {
        public GameObject knightVisual, mageVisual;
        public PlayerAttack swordAttack;
        public MageAttack mageAttack;
        public Sprite knightPortrait, magePortrait, heavyPortrait;
        public FighterLoadout loadout;
        public Image preview;
        public Button knightButton, mageButton, heavyButton;
        public TMP_Text description, setupControls, pauseAttack, pauseShield;
    }
    [SerializeField] private PlayerChoice[] players;
    [SerializeField] private TMP_Text hudControls;
    private static readonly FighterType[] choices = new FighterType[2];
    private bool locked;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetChoices() { choices[0] = choices[1] = FighterType.Knight; }
    private void Start()
    {
        for(int i=0;i<players.Length;i++)
        {
            int index=i;
            players[i].knightButton.onClick.AddListener(()=>SelectFighter(index,FighterType.Knight));
            players[i].mageButton.onClick.AddListener(()=>SelectFighter(index,FighterType.Mage));
            players[i].heavyButton.onClick.AddListener(()=>SelectFighter(index,FighterType.Heavy));
            Apply(i);
        }
    }
    public void SelectFighter(int index, FighterType fighter)
    {
        if(locked || index<0 || index>=players.Length || fighter<FighterType.Knight || fighter>FighterType.Heavy) return;
        choices[index]=fighter;
        Apply(index);
    }
    public void LockChoices() { locked=true; }
    public Sprite SelectedPortrait(int index)
    {
        var p=players[index];
        return choices[index]==FighterType.Mage ? p.magePortrait : choices[index]==FighterType.Heavy ? p.heavyPortrait : p.knightPortrait;
    }
    private static void Style(Button button,bool selected)
    {
        button.image.color=selected ? new Color(1f,.84f,.57f) : new Color(.15f,.18f,.23f);
        button.GetComponentInChildren<TMP_Text>(true).color=selected ? new Color(.1f,.08f,.06f) : Color.white;
    }
    private void Apply(int i)
    {
        var p=players[i];
        var type=choices[i];
        p.loadout.Apply(type);
        bool mage=type==FighterType.Mage;
        p.preview.sprite=SelectedPortrait(i);
        p.preview.preserveAspect=true;
        Style(p.knightButton,type==FighterType.Knight);
        Style(p.mageButton,mage);
        Style(p.heavyButton,type==FighterType.Heavy);
        p.description.text=mage ? "MAGE / Ranged - 80 HP" : type==FighterType.Heavy ? "HEAVY / Slower - 150 HP" : "KNIGHT / Balanced - 100 HP";
        p.setupControls.text=i==0 ? (mage ? "WASD Move / T Cast" : "WASD Move / T Attack / Y Shield") : (mage ? "Arrows Move / , Cast" : "Arrows Move / , Attack / . Shield");
        p.pauseAttack.text=i==0 ? (mage ? "T (Cast)" : "T") : (mage ? "Comma (Cast)" : "Comma ( , )");
        p.pauseShield.text=mage ? "None" : (i==0 ? "Y" : "Period ( . )");
        hudControls.text="<color=#59B8FF>P1</color> WASD / T "+(choices[0]==FighterType.Mage ? "Cast" : "Attack / Y Shield")+"     <color=#FF6464>P2</color> Arrows / , "+(choices[1]==FighterType.Mage ? "Cast" : "Attack / . Shield")+"     Esc Pause";
    }
}
