using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Selects one baked arena; inactive maps have no active colliders, props or traps.</summary>
public sealed class ArenaMapSelection : MonoBehaviour
{
    [System.Serializable]
    public class Arena
    {
        public string title;
        [TextArea] public string description;
        public GameObject root;
        public Vector2 playerOneSpawn;
        public Vector2 playerTwoSpawn;
    }

    [SerializeField] private Arena[] arenas;
    [SerializeField] private Button[] mapButtons;
    [SerializeField] private TMP_Text descriptionLabel;
    [SerializeField] private TMP_Text currentMapLabel;
    [SerializeField] private PlayerMovement playerOne;
    [SerializeField] private PlayerMovement playerTwo;
    private static int selectedChoice;
    private static int lastArena;
    private bool locked;
    private readonly UnityEngine.Events.UnityAction[] handlers = new UnityEngine.Events.UnityAction[4];
    public int SelectedChoice => selectedChoice;
    public int ActiveMapIndex { get; private set; }
    public int MapCount => arenas.Length;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() { selectedChoice = 0; lastArena = 0; }

    private void Awake()
    {
        if (arenas == null || arenas.Length == 0) return;
        selectedChoice = Mathf.Clamp(selectedChoice, 0, arenas.Length);
        ApplyArena(selectedChoice < arenas.Length ? selectedChoice : Mathf.Clamp(lastArena, 0, arenas.Length - 1));
    }

    private void Start()
    {
        for (int i = 0; i < mapButtons.Length && i < handlers.Length; i++)
        {
            int choice = i;
            handlers[i] = () => SelectMap(choice);
            mapButtons[i].onClick.AddListener(handlers[i]);
        }
        RefreshLabels();
    }

    public void SelectMap(int choice)
    {
        if (locked || choice < 0 || choice > arenas.Length) return;
        selectedChoice = choice;
        if (choice < arenas.Length) ApplyArena(choice);
        RefreshLabels();
    }

    // Called before gameplay is enabled, including Play Again / restart.
    public void PrepareRound()
    {
        if (arenas == null || arenas.Length == 0) return;
        int index = selectedChoice == arenas.Length ? Random.Range(0, arenas.Length) : selectedChoice;
        ApplyArena(index);
        lastArena = index;
        locked = true;
        foreach (var button in mapButtons) if (button != null) button.interactable = false;
        RefreshLabels();
    }

    private void ApplyArena(int index)
    {
        ActiveMapIndex = index;
        for (int i = 0; i < arenas.Length; i++)
            if (arenas[i].root != null) arenas[i].root.SetActive(i == index);
        PlacePlayer(playerOne, arenas[index].playerOneSpawn);
        PlacePlayer(playerTwo, arenas[index].playerTwoSpawn);
        Physics2D.SyncTransforms();
        if (currentMapLabel != null) currentMapLabel.text = arenas[index].title;
    }

    private static void PlacePlayer(PlayerMovement player, Vector2 position)
    {
        if (player == null) return;
        player.transform.position = new Vector3(position.x, position.y, player.transform.position.z);
        if (player.TryGetComponent<Rigidbody2D>(out var body))
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }
    }

    private void RefreshLabels()
    {
        if (descriptionLabel != null)
            descriptionLabel.text = selectedChoice == arenas.Length
                ? "A random arena each round. Crest and traps on every map."
                : arenas[selectedChoice].description;
        for (int i = 0; i < mapButtons.Length; i++)
        {
            if (mapButtons[i] == null) continue;
            var image = mapButtons[i].GetComponent<Image>();
            if (image != null) image.color = i == selectedChoice
                ? new Color(.37f, .25f, .12f, 1f) : new Color(.12f, .14f, .2f, 1f);
        }
    }

    private void OnDestroy()
    {
        if (mapButtons == null) return;
        for (int i = 0; i < mapButtons.Length && i < handlers.Length; i++)
            if (mapButtons[i] != null && handlers[i] != null) mapButtons[i].onClick.RemoveListener(handlers[i]);
    }
}
