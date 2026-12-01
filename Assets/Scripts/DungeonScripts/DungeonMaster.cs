using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DungeonMaster : MonoBehaviour
{
    public static DungeonMaster Instance { get; private set; }

    private const string SavedFloorKey = "SavedDungeonFloor";

    [Header("Dungeon Progress")]
    [SerializeField] private int currentFloor = 1;

    [Header("Scenes")]
    [SerializeField] private string dungeonSceneName = "Dungeon";
    [SerializeField] private string saveRoomSceneName = "SaveRoom";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Enemy Scaling Settings")]
    [SerializeField] private int baseEnemyCount = 5;
    [SerializeField] private int enemiesPerFloor = 2;
    [SerializeField] private int maxEnemiesCap = 30;

    [Header("References")]
    [SerializeField] private GameObject defaultEnemyPrefab;

    private List<GameObject> activeEnemies = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int GetTargetEnemyCount()
    {
        int target = baseEnemyCount + ((currentFloor - 1) * enemiesPerFloor);
        return Mathf.Min(target, maxEnemiesCap);
    }

    public GameObject GetEnemyPrefabForLevel(int floor)
    {
        return defaultEnemyPrefab;
    }

    public void ConfigureEnemyStats(GameObject enemyInstance)
    {
        EnemyController enemy = enemyInstance.GetComponent<EnemyController>();
        if (enemy != null)
        {
            // Future stat scaling hook
        }
    }

    public bool IsSaveRoomFloor(int floor)
    {
        return floor > 0 && floor % 3 == 0;
    }

    public void StartNewGame()
    {
        currentFloor = 1;
        ClearEnemies();
        LoadDungeonScene();
    }

    public bool HasSavedGame()
    {
        return PlayerPrefs.HasKey(SavedFloorKey);
    }

    public void LoadSavedGame()
    {
        if (!HasSavedGame())
        {
            Debug.LogWarning("No saved floor found. Starting a new game at Floor 1.");
            StartNewGame();
            return;
        }

        currentFloor = Mathf.Max(1, PlayerPrefs.GetInt(SavedFloorKey, 1));
        ClearEnemies();

        if (IsSaveRoomFloor(currentFloor))
        {
            LoadSaveRoomScene();
        }
        else
        {
            LoadDungeonScene();
        }
    }

    public void SaveCurrentFloor()
    {
        PlayerPrefs.SetInt(SavedFloorKey, currentFloor);
        PlayerPrefs.Save();
        Debug.Log($"Saved current floor: {currentFloor}");
    }

    /// <summary>
    /// Called when exiting a generated dungeon level to move to the next floor.
    /// If the next floor is every 3rd level (3, 6, 9...), loads the Save Room scene.
    /// </summary>
    public void AdvanceToNextFloor(RoomFirstDungeonGenerator generator = null)
    {
        currentFloor++;
        ClearEnemies();

        if (IsSaveRoomFloor(currentFloor))
        {
            LoadSaveRoomScene();
        }
        else if (SceneManager.GetActiveScene().name == dungeonSceneName && generator != null)
        {
            generator.GenerateDungeon();
        }
        else
        {
            LoadDungeonScene();
        }
    }

    /// <summary>
    /// Called when leaving the Save Room via its exit tile/trigger to continue into the dungeon.
    /// Advances past the save floor (e.g. Floor 3 -> Floor 4) and generates the next level.
    /// </summary>
    public void ExitSaveRoomToDungeon()
    {
        currentFloor++;
        ClearEnemies();
        LoadDungeonScene();
    }

    public void LoadDungeonScene()
    {
        if (SceneManager.GetActiveScene().name == dungeonSceneName)
        {
            RoomFirstDungeonGenerator generator = FindAnyObjectByType<RoomFirstDungeonGenerator>();
            if (generator != null)
            {
                generator.GenerateDungeon();
                return;
            }
        }

        SceneManager.LoadScene(dungeonSceneName);
    }

    public void LoadSaveRoomScene()
    {
        SceneManager.LoadScene(saveRoomSceneName);
    }

    public void LoadMainMenuScene()
    {
        ClearEnemies();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void SetLevel(int floor)
    {
        currentFloor = Mathf.Max(1, floor);
    }

    public int GetCurrentLevel() => currentFloor;

    public void RegisterEnemy(GameObject enemy)
    {
        if (enemy != null && !activeEnemies.Contains(enemy))
        {
            activeEnemies.Add(enemy);
        }
    }

    public void ClearEnemies()
    {
        foreach (var enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        activeEnemies.Clear();
    }
}