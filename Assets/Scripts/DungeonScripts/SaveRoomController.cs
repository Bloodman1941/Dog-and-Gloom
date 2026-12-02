using UnityEngine;

public class SaveRoomController : MonoBehaviour
{
    [Header("Player Spawning")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform playerSpawnPoint;

    private void Start()
    {
        if (DungeonMaster.Instance != null)
        {
            DungeonMaster.Instance.SaveCurrentFloor();
        }

        SpawnPlayerInSaveRoom();
    }

    private void SpawnPlayerInSaveRoom()
    {
        GameObject[] existingPlayers = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject p in existingPlayers)
        {
            Destroy(p);
        }

        Vector3 spawnPos = playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.zero;
        spawnPos.z = 0f;

        GameObject spawnedPlayer = null;
        if (playerPrefab != null)
        {
            spawnedPlayer = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
            spawnedPlayer.tag = "Player";
        }
        else
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null)
            {
                found.transform.position = spawnPos;
                spawnedPlayer = found;
            }
        }

        if (spawnedPlayer != null && Camera.main != null)
        {
            CameraFollowPlayer camFollow = Camera.main.GetComponent<CameraFollowPlayer>();
            if (camFollow == null)
            {
                camFollow = Camera.main.gameObject.AddComponent<CameraFollowPlayer>();
            }
            camFollow.player = spawnedPlayer.transform;
        }
    }
}
