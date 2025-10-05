using System.Collections.Specialized;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private InputActions input_actions;
    private MovementState movement_state = MovementState.FALLING;
    private float last_jump_time = float.NegativeInfinity;
    private float last_dash_time = float.NegativeInfinity;
    private bool dash_charge = false;
    private bool double_jump_charge = false;
    public bool can_dash = false;
    public bool can_wall_climb = false;
    public bool can_double_jump = false;

    public enum MovementState
    {
        GROUNDED,
        FALLING,
        JUMPING,
        DASH_LEFT,
        DASH_RIGHT,
        WALL_SLIDE_LEFT,
        WALL_SLIDE_RIGHT,
        WALL_JUMP_LEFT,
        WALL_JUMP_RIGHT,
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        input_actions = new InputActions();
        input_actions.Enable();
    }

    private void Update()
    {
        Vector3 camera_position = Vector3.Lerp(Camera.main.transform.position, transform.position, Time.deltaTime * 6);
        //camera_position.x = transform.position.x;
        camera_position.z = -10;
        Camera.main.transform.position = camera_position;
    }

    private void FixedUpdate()
    {
        if(IsGrounded())
        {
            dash_charge = true;
            double_jump_charge = true;
        }
        Vector2 velocity = rb.linearVelocity;
        velocity.y -= 9.8f * 2 * Time.fixedDeltaTime;
        if(velocity.y < -GetMaxFallSpeed())
        {
            velocity.y = -GetMaxFallSpeed();
        }
        Vector2 movement = input_actions.Player.Move.ReadValue<Vector2>();
        velocity.x = movement.x * 5;
        if(Time.time < last_dash_time + 0.15f)
        {
            if(movement_state == MovementState.DASH_LEFT)
            {
                velocity.x = -20;
                velocity.y = 0;
            }
            if (movement_state == MovementState.DASH_RIGHT)
            {
                velocity.x = 20;
                velocity.y = 0;
            }
        }
        else
        {
            if (movement_state == MovementState.DASH_LEFT)
            {
                movement_state = MovementState.FALLING;
            }
            if (movement_state == MovementState.DASH_RIGHT)
            {
                movement_state = MovementState.FALLING;
            }
        }
        if (Time.time < last_jump_time + 0.1f)
        {
            if (movement_state == MovementState.WALL_JUMP_LEFT)
            {
                velocity.x = 5;
            }
            if(movement_state == MovementState.WALL_JUMP_RIGHT)
            {
                velocity.x = -5;
            }
        }
        else
        {
            if (movement_state == MovementState.WALL_JUMP_LEFT)
            {
                movement_state = MovementState.JUMPING;
            }
            if (movement_state == MovementState.WALL_JUMP_RIGHT)
            {
                movement_state = MovementState.JUMPING;
            }
        }
        if (IsGrounded() && input_actions.Player.Jump.WasPressedThisFrame())
        {
            velocity.y = 10;
            last_jump_time = Time.time;
            if(movement_state == MovementState.WALL_SLIDE_LEFT)
            {
                movement_state = MovementState.WALL_JUMP_LEFT;
            }
            if (movement_state == MovementState.WALL_SLIDE_RIGHT)
            {
                movement_state = MovementState.WALL_JUMP_RIGHT;
            }
            if(movement_state == MovementState.GROUNDED)
            {
                movement_state = MovementState.JUMPING;
            }
        }
        if(dash_charge && input_actions.Player.Sprint.WasPressedThisFrame() && Time.time > last_dash_time + 0.4f)
        {
            last_dash_time = Time.time;
            dash_charge = false;
            if(movement_state == MovementState.GROUNDED)
            {
                dash_charge = true;
            }
            if (movement.x < 0)
            {
                movement_state = MovementState.DASH_LEFT;
            }
            if(movement.x > 0)
            {
                movement_state = MovementState.DASH_RIGHT;
            }
        }
        if(movement_state == MovementState.FALLING && input_actions.Player.Jump.WasPressedThisFrame() && double_jump_charge)
        {
            velocity.y = 10;
            last_jump_time = Time.time;
            movement_state = MovementState.JUMPING;
        }
        if (velocity.y < 0 && movement_state == MovementState.JUMPING)
        {
            movement_state = MovementState.FALLING;
        }
        if (!input_actions.Player.Jump.IsPressed() && movement_state == MovementState.JUMPING)
        {
            velocity.y = 0;
            movement_state = MovementState.FALLING;
        }
        rb.linearVelocity = velocity;
    }

    public bool IsGrounded()
    {
        if(movement_state == MovementState.GROUNDED)
        {
            return true;
        }
        if(movement_state == MovementState.WALL_SLIDE_LEFT)
        {
            return true;
        }
        if(movement_state == MovementState.WALL_SLIDE_RIGHT)
        {
            return true;
        }
        return false;
    }

    public float GetMaxFallSpeed()
    {
        if (movement_state == MovementState.WALL_SLIDE_LEFT || movement_state == MovementState.WALL_SLIDE_RIGHT)
        {
            return 3f;
        }
        return float.MaxValue;
    }

    private void CheckGrounded(Collision2D collision)
    {
        if (movement_state == MovementState.JUMPING)
        {
            return;
        }
        if (movement_state == MovementState.WALL_JUMP_LEFT)
        {
            return;
        }
        if (movement_state == MovementState.WALL_JUMP_RIGHT)
        {
            return;
        }
        if (movement_state == MovementState.DASH_LEFT)
        {
            return;
        }
        if (movement_state == MovementState.DASH_RIGHT)
        {
            return;
        }
        ContactPoint2D[] points = new ContactPoint2D[collision.contactCount];
        collision.GetContacts(points);
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D point = points[i];
            if (point.normal.y == 1)
            {
                movement_state = MovementState.GROUNDED;
                return;
            }
            if (can_wall_climb)
            {
                if (point.normal.x == -1)
                {
                    movement_state = MovementState.WALL_SLIDE_RIGHT;
                }
                if (point.normal.x == 1)
                {
                    movement_state = MovementState.WALL_SLIDE_LEFT;
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGrounded(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckGrounded(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(movement_state == MovementState.JUMPING)
        {
            return;
        }
        if (movement_state == MovementState.WALL_JUMP_LEFT)
        {
            return;
        }
        if (movement_state == MovementState.WALL_JUMP_RIGHT)
        {
            return;
        }
        if (movement_state == MovementState.DASH_LEFT)
        {
            return;
        }
        if (movement_state == MovementState.DASH_RIGHT)
        {
            return;
        }
        movement_state = MovementState.FALLING;
    }
}
