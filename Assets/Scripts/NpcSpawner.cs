using UnityEngine;

public class NpcSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Setup")]
    public GameObject baseCharacterPrefab;
    public GameObject guard;
    public GameObject king;
    public GameObject merchant;
    public GameObject oldMaid;
    public GameObject oldMan;
    public GameObject oldWoman;
    public GameObject princess;
    public GameObject woman;

    public Sprite[] avatarSprites;         
    public float spacingX = 2.0f;          

    void Start()
    {
        SpawnClones();
    }

    void SpawnClones()
    {
        DeployClone(guard);
        DeployClone(king);
        DeployClone(merchant);
        DeployClone(oldMaid);
        DeployClone(oldMan);
        DeployClone(oldWoman);
        DeployClone(princess);
        DeployClone(woman);
    }

    void DeployClone(GameObject npc) {
        Instantiate(npc);
    }
}

