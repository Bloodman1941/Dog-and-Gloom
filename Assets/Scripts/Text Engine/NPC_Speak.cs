using UnityEngine;

[RequireComponent(typeof(Collider2D))]


public class NPC_Speak : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    //[SerializeField] private NpcDialogueData dialogueData;
    //[SerializeField] private UI_Assistant dialogueTrigger;
    private NpcDialogueData dialogueData;
    private UI_Assistant dialogueTrigger;
    [SerializeField] private SpriteRenderer npcRenderer;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private bool onlyHighlightInRange = true;

    [Header("Hover Highlight")]
    [SerializeField] private Color hoverTint = new Color(1.2f, 1.2f, 1.2f, 1f);

    private Color originalColor;
    private bool isHovered;

    private void Start()
    {
        GameObject DataTag = GameObject.FindWithTag("NpcDialogueData");
        GameObject UITag = GameObject.FindWithTag("UI_Assistant");

        dialogueData = DataTag.GetComponent<NpcDialogueData>();
        dialogueTrigger = UITag.GetComponent<UI_Assistant>();
    }
    private void Awake()
    {
        if (dialogueData == null)
            dialogueData = GetComponent<NpcDialogueData>();

        if (npcRenderer == null)
            npcRenderer = GetComponent<SpriteRenderer>();

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerTransform = player.transform;
        }

        if (npcRenderer != null)
            originalColor = npcRenderer.color;
    }

    private void Update()
    {
        if (isHovered && onlyHighlightInRange)
        {
            SetHighlight(IsPlayerInRange());
        }
    }

    private void OnMouseEnter()
    {
        isHovered = true;

        if (!onlyHighlightInRange || IsPlayerInRange())
        {
            SetHighlight(true);
        }
    }

    private void OnMouseExit()
    {
        isHovered = false;
        SetHighlight(false);
    }

    private void OnMouseDown()
    {
        if (playerTransform == null || dialogueData == null || dialogueTrigger == null)
        {
            Debug.LogWarning($"Missing reference on {gameObject.name}.");
            return;
        }

        if (IsPlayerInRange())
        {
            string currentSpriteName = npcRenderer.sprite.name;
            dialogueTrigger.SetDialogue(dialogueData.GetLinesBySpriteName(currentSpriteName), currentSpriteName);
        }
        else
        {
            Debug.Log("Move closer to talk.");
        }
    }

    private bool IsPlayerInRange()
    {
        if (playerTransform == null) return false;
        return Vector2.Distance(transform.position, playerTransform.position) <= interactionDistance;
    }

    private void SetHighlight(bool active)
    {
        if (npcRenderer == null) return;
        npcRenderer.color = active ? hoverTint : originalColor;
    }
}


