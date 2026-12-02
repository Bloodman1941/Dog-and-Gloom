using UnityEngine;
//using static UnityEngine.RuleTile.TilingRuleOutput;

public class FollowPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform player;
    private Vector2 movement;
    public float offset = 0.1f;
    float baseScaleX = 0.08f;
    bool flipped = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        FlipGloom();
        if (flipped) { offset = (Mathf.Abs(offset)*1); }
        else { offset = (Mathf.Abs(offset) * -1); }
        transform.position = new Vector3(player.position.x + offset * 2, player.position.y + Mathf.Abs(offset), 0);
    }


    private void FlipGloom() {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        if (movement.x != null)
        {
            if (movement.x < 0)
            {
                Vector3 newScale = transform.localScale;
                newScale.x = baseScaleX * -1;
                transform.localScale = newScale;
                flipped = true;
            }
            else if (movement.x > 0)
            {
                Vector3 newScale = transform.localScale;
                newScale.x = baseScaleX;
                transform.localScale = newScale;
                flipped = false;
            }
        }

    }
}