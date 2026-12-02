using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SaveRoomExit : MonoBehaviour
{
    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTransitioning) return;

        if (other.CompareTag("Player"))
        {
            isTransitioning = true;

            if (DungeonMaster.Instance != null)
            {
                DungeonMaster.Instance.ExitSaveRoomToDungeon();
            }
            else
            {
                Debug.LogWarning("DungeonMaster instance not found. Cannot exit save room.");
            }
        }
    }
}
