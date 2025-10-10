using UnityEngine;

public class Platform : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 previous_position;
    private bool player_touching = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        /*if(player_touching)
        {
            Player.instance.AddPosition(movement);
        }*/
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckPlayer(collision, true);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckPlayer(collision, true);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        CheckPlayer(collision, false);
    }

    private void CheckPlayer(Collision2D collision, bool touching_state)
    {
        if(collision.gameObject == Player.instance.gameObject)
        {
            player_touching = touching_state;
        }
    }
}
