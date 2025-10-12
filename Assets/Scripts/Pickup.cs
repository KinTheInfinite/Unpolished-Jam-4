using UnityEngine;
using UnityEngine.Events;

public class Pickup : MonoBehaviour
{
    public UnityEvent on_trigger;

    public static void UnlockDash()
    {
        Player.instance.can_dash = true;
    }

    public static void UnlockClimb()
    {
        Player.instance.can_wall_climb = true;
    }

    public static void UnlockDoubleJump()
    {
        Player.instance.can_double_jump = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == Player.instance.gameObject)
        {
            Destroy(this.gameObject);
            on_trigger.Invoke();
            AudioManager.PlayFragmentAudio();
        }
    }
}
