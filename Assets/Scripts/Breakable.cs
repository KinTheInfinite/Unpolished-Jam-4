using UnityEngine;

public class Breakable : MonoBehaviour
{
    public float break_time = 1;
    public float reform_time = 1;
    private float time_passed = 0;
    private BreakStatus status = BreakStatus.Reformed;
    private SpriteRenderer sprite_renderer;
    private Collider2D collider_2d;

    public enum BreakStatus
    {
        Breaking,
        Reforming,
        Reformed,
    }

    private void Awake()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
        collider_2d = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        time_passed += Time.fixedDeltaTime;
        if(status == BreakStatus.Reformed)
        {
            return;
        }
        if(status == BreakStatus.Breaking)
        {
            float percentage = Mathf.Min(time_passed / break_time, 1);
            Color color = sprite_renderer.color;
            color.a = 1 - percentage;
            sprite_renderer.color = color;
            if(percentage == 1)
            {
                collider_2d.enabled = false;
                status = BreakStatus.Reforming;
                time_passed = 0;
            }
        }
        if (status == BreakStatus.Reforming)
        {
            float percentage = Mathf.Min(time_passed / reform_time, 1);
            if(percentage == 1)
            {
                Color color = sprite_renderer.color;
                color.a = percentage;
                sprite_renderer.color = color;
                collider_2d.enabled = true;
                status = BreakStatus.Reformed;
                time_passed = 0;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // For PlatformEffector2D
        if (!collision.enabled)
        {
            return;
        }
        if(status != BreakStatus.Reformed)
        {
            return;
        }
        if (collision.gameObject == Player.instance.gameObject)
        {
            status = BreakStatus.Breaking;
            time_passed = 0;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // For PlatformEffector2D
        if (!collision.enabled)
        {
            return;
        }
        if (status != BreakStatus.Reformed)
        {
            return;
        }
        if (collision.gameObject == Player.instance.gameObject)
        {
            status = BreakStatus.Breaking;
            time_passed = 0;
        }
    }
}
