using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Optional UI References")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadGameButton;
    [SerializeField] private Button exitButton;

    private void Start()
    {
        if (loadGameButton != null && DungeonMaster.Instance != null)
        {
            loadGameButton.interactable = DungeonMaster.Instance.HasSavedGame();
        }
    }

    public void OnNewGameClicked()
    {
        if (DungeonMaster.Instance != null)
        {
            DungeonMaster.Instance.StartNewGame();
        }
    }

    public void OnLoadGameClicked()
    {
        if (DungeonMaster.Instance != null)
        {
            DungeonMaster.Instance.LoadSavedGame();
        }
    }

    public void OnExitClicked()
    {
        Debug.Log("Exiting game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}