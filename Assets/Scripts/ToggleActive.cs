using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ToggleActive : MonoBehaviour
{
    public List<float> toggle_time = new List<float>();
    public List<bool> toggle_state = new List<bool>();
    public bool show_faded = true;
    private float current_time_left = 0;
    private int current_index = 0;
    private bool active_state = true;
    private Collider2D our_collider;
    private Vector3 initial_position;
    public float active_alpha = 1;
    public float inactive_alpha = 0.05f;
    public bool instant_particles = false;

    private void Start()
    {
        initial_position = transform.position;
        our_collider = GetComponent<Collider2D>();
        current_time_left = toggle_time[current_index];
        UpdateState();
    }

    private void FixedUpdate()
    {
        current_time_left -= Time.fixedDeltaTime;
        if (current_time_left < 0)
        {
            current_index = (current_index + 1) % toggle_time.Count;
            UpdateState();
            // Add whatever is left in the current time left that is now negative to make stuff not desync as hard?
            current_time_left = toggle_time[current_index] + current_time_left;
        }
    }

    private void UpdateState()
    {
        // Check if we are actually swapping states and can move the object back by the same offset
        if (toggle_state[current_index] && active_state == false)
        {
            // Set Active
            if (our_collider != null)
            {
                our_collider.enabled = true;
            }
            foreach (SpriteRenderer sprite_renderer in GetComponents<SpriteRenderer>())
            {
                Color color = sprite_renderer.color;
                color.a = active_alpha;
                sprite_renderer.color = color;
            }
            foreach (SpriteRenderer sprite_renderer in GetComponentsInChildren<SpriteRenderer>())
            {
                Color color = sprite_renderer.color;
                color.a = active_alpha;
                sprite_renderer.color = color;
            }
            foreach (ParticleSystem system in GetComponentsInChildren<ParticleSystem>())
            {
                if (instant_particles)
                {
                    system.Simulate(10, true);
                }
                system.Play();
            }
            foreach (Animator animator in GetComponentsInChildren<Animator>())
            {
                animator.enabled = true;
            }
            active_state = true;
        }
        else if (!toggle_state[current_index] && active_state == true)
        {
            // Set Inactive
            if (our_collider != null)
            {
                our_collider.enabled = false;
            }
            float faded_alpha = inactive_alpha;
            if (!show_faded)
            {
                faded_alpha = 0;
            }
            foreach (SpriteRenderer sprite_renderer in GetComponents<SpriteRenderer>())
            {
                Color color = sprite_renderer.color;
                color.a = faded_alpha;
                sprite_renderer.color = color;
            }
            foreach (SpriteRenderer sprite_renderer in GetComponentsInChildren<SpriteRenderer>())
            {
                Color color = sprite_renderer.color;
                color.a = faded_alpha;
                sprite_renderer.color = color;
            }
            foreach (ParticleSystem system in GetComponentsInChildren<ParticleSystem>())
            {
                system.Stop();
                if (instant_particles)
                {
                    system.Clear();
                }
            }
            foreach (Animator animator in GetComponentsInChildren<Animator>())
            {
                animator.enabled = false;
            }
            active_state = false;
        }
    }

    public void Reset()
    {
        transform.position = initial_position;
        current_index = 0;
        current_time_left = toggle_time[current_index];
        UpdateState();
    }

    // Resets all gameobjects with the same parent as this one (generally the level)
    public void ResetAll()
    {
        if (transform.parent == null)
        {
            return;
        }
        ToggleActive[] toggles = transform.parent.GetComponentsInChildren<ToggleActive>();
        for (int i = 0; i < toggles.Length; i++)
        {
            toggles[i].Reset();
        }
    }
}