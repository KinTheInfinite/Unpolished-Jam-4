using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Moving : MonoBehaviour
{
    private Rigidbody2D rb;
    public List<MovingGoal> goals = new List<MovingGoal>();
    private int current_index = 0;
    private float current_time = 0;
    private float time_to_complete = 0;
    public bool carry_player = true;
    private bool player_touching = false;
    private Vector3 previous_position = new Vector3(0, 0, 0);
    private Vector2 current_velocity = new Vector2(0, 0);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Current goal is 1 since we started at 0 presumably
        UpdateCurrentGoal(1);
    }

    private void FixedUpdate()
    {
        current_time += Time.fixedDeltaTime;
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        MovingGoal current_goal = GetCurrentGoal();
        MovingGoal previous_goal = GetPreviousGoal();
        float percentage_completion = Mathf.Max(Mathf.Min(current_time / time_to_complete, 1), 0);
        Vector3 difference = current_goal.transform.position - previous_goal.transform.position;
        difference.z = 0;
        Vector3 new_position = previous_goal.transform.position + difference * percentage_completion;
        if(time_to_complete == 0)
        {
            transform.position = new_position;
        }
        else
        {
            rb.MovePosition(new_position);
        }
        Vector3 movement = new_position - previous_position;
        movement.z = 0;
        // Help with jump boosting by only updating when movement is zero for a bit after stopping
        if(!(current_velocity.y > 0 && movement.magnitude < 0.01f && current_time <= time_to_complete + 0.25f))
        {
            current_velocity.x = movement.x;
            current_velocity.y = movement.y;
            current_velocity /= Time.fixedDeltaTime;
        }
        if(carry_player && player_touching && time_to_complete != 0)
        {
            // Physics system will already do this for us
            if(movement.y > 0)
            {
                movement.y = 0;
            }
            Player.instance.AddPosition(movement);
        }
        previous_position = new_position;
        if (current_time >= time_to_complete + current_goal.stop_time)
        {
            UpdateCurrentGoal(current_index + 1);
        }
    }

    private void UpdateCurrentGoal(int index)
    {
        MovingGoal previous_goal = GetCurrentGoal();
        index %= goals.Count;
        current_index = index;
        current_time -= time_to_complete + previous_goal.stop_time;
        MovingGoal current_goal = GetCurrentGoal();
        if (current_goal.MovesBySpeed())
        {
            Vector3 difference = current_goal.transform.position - previous_goal.transform.position;
            difference.z = 0;
            time_to_complete = difference.magnitude / current_goal.speed_or_time;
        }
        if (current_goal.MovesByTime())
        {
            time_to_complete = current_goal.speed_or_time;
        }
        UpdatePosition();
    }

    private MovingGoal GetPreviousGoal()
    {
        int target = current_index - 1;
        if(target < 0)
        {
            target += goals.Count;
        }
        return goals[target];
    }

    private MovingGoal GetCurrentGoal()
    {
        return goals[current_index];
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
        if (collision.gameObject == Player.instance.gameObject)
        {
            player_touching = touching_state;
            // Apply velocity
            if(touching_state == false)
            {
                Player.instance.AddVelocity(current_velocity);
            }
        }
    }
}
