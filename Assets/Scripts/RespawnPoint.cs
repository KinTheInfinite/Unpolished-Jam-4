using UnityEngine;

public class RespawnPoint : MonoBehaviour
{
    public static RespawnPoint current;
    private Color inactive_color = new Color32(100, 100, 100, 255);
    private Color active_color = new Color32(0, 255, 0, 255);
    private SpriteRenderer sprite_renderer;

    private void Awake()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if(current == this)
        {
            sprite_renderer.color = active_color;
        }
        else
        {
            sprite_renderer.color = inactive_color;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == Player.instance.gameObject && current != this)
        {
            current = this;
            ParticleManager.SpawnCheckpointParticles(transform.position + new Vector3(0, -0.15f, 0));
            TextManager.ShowCheckpointText(transform.position);
            AudioManager.PlayCheckpointAudio();
        }
    }
}
