using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
    public UnityEvent on_trigger;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject == Player.instance.gameObject)
        {
            on_trigger.Invoke();
        }
    }
}
