using TMPro;
using UnityEngine;

public class FloorDisplayUI : MonoBehaviour
{
    [SerializeField] private TMP_Text floorText;
    [SerializeField] private string prefix = "Current Floor: ";

    private int lastDisplayedFloor = -1;

    private void Awake()
    {
        if (floorText == null)
        {
            floorText = GetComponent<TMP_Text>();
        }
    }

    void Update()
    {
        if (floorText == null)
        {
            floorText = GetComponentInChildren<TMP_Text>();
            if (floorText == null) return;
        }

        int currentFloor = DungeonMaster.Instance.GetCurrentLevel();
        if (currentFloor != lastDisplayedFloor)
        {
            lastDisplayedFloor = currentFloor;
            floorText.text = $"{prefix}{currentFloor}";
        }
    }
}
