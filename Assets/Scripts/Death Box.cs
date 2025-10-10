using UnityEngine;

public class DeathBox : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == Player.instance.gameObject)
        {
            ResetPlayer();
        }
    }

    public static void ResetPlayer()
    {
        if (RespawnPoint.current == null)
        {
            Player.instance.transform.position = Player.starting_position;
        }
        else
        {
            Player.instance.gameObject.transform.position = RespawnPoint.current.transform.position;
        }
        Player.instance.disabled_movement_seconds = 0.5f;
    }
}
