using System.Collections.Specialized;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player instance;
    public static Vector3 starting_position;
    private Rigidbody2D rb;
    private Animator animator;
    private InputActions input_actions;
    private MovementState movement_state = MovementState.FALLING;
    private float last_jump_time = float.NegativeInfinity;
    private float last_dash_time = float.NegativeInfinity;
    private bool dash_charge = false;
    private bool double_jump_charge = false;
    private bool noclipping = false;
    public bool can_dash = false;
    public bool can_wall_climb = false;
    public bool can_double_jump = false;
    public float disabled_movement_seconds = 0;
    private float hold_restart_seconds = 0;

    public enum MovementState
    {
        GROUNDED = 0,
        FALLING = 1,
        JUMPING = 2,
        DASH_LEFT = 3,
        DASH_RIGHT = 4,
        WALL_SLIDE_LEFT = 5,
        WALL_SLIDE_RIGHT = 6,
        WALL_JUMP_LEFT = 7,
        WALL_JUMP_RIGHT = 8,
    }

    private void Awake()
    {
        instance = this;
        starting_position = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        input_actions = new InputActions();
        input_actions.Enable();
    }

    private void Update()
    {
        Vector3 camera_position = Vector3.Lerp(Camera.main.transform.position, transform.position, Time.deltaTime * 6);
        //camera_position.x = transform.position.x;
        camera_position.z = -10;
        Camera.main.transform.position = camera_position;
        //animator.SetInteger("State", (int) movement_state);
    }

    private void FixedUpdate()
    {
        if (input_actions.Player.Restart.WasPressedThisFrame())
        {
            DeathBox.ResetPlayer();
        }
        if(input_actions.Player.Restart.IsPressed())
        {
            hold_restart_seconds += Time.fixedDeltaTime;
            if(hold_restart_seconds >= 6)
            {
                transform.position = new Vector3(0, 0, 0);
                hold_restart_seconds = 0;
            }
        }
        else
        {
            hold_restart_seconds = 0;
        }
        if (input_actions.Player.Noclip.WasPressedThisFrame())
        {
            noclipping = !noclipping;
        }
        /*if (noclipping)
        {
            rb.MovePosition(rb.position + input_actions.Player.Move.ReadValue<Vector2>() * Time.fixedDeltaTime * 30);
            rb.linearVelocity = new Vector3(0, 0, 0);
            return;
        }*/
        Vector2 velocity = rb.linearVelocity;
        if (IsGrounded())
        {
            dash_charge = true;
            double_jump_charge = true;
        }
        velocity.x *= 0.5f;
        velocity.y -= 9.8f * 2 * Time.fixedDeltaTime;
        if (movement_state == MovementState.GROUNDED)
        {
            velocity.y = 0;
        }
        if (velocity.y < -GetMaxFallSpeed())
        {
            velocity.y = -GetMaxFallSpeed();
        }
        disabled_movement_seconds -= Time.fixedDeltaTime;
        if (disabled_movement_seconds > 0)
        {
            velocity.x = 0;
            rb.linearVelocity = velocity;
            return;
        }
        Vector2 movement = input_actions.Player.Move.ReadValue<Vector2>();
        movement.y = 0;
        movement.Normalize();
        /*animator.SetInteger("MoveX", (int) Mathf.Round(movement.x));
        Vector3 scale = animator.transform.localScale;
        if (movement.x < 0)
        {
            scale.x = -1;
        }
        else
        {
            scale.x = 1;
        }
        animator.transform.localScale = scale;*/
        velocity.x += movement.x * 3.5f;
        if (Time.time < last_dash_time + 0.15f)
        {
            if (movement_state == MovementState.DASH_LEFT)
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
            if (movement_state == MovementState.WALL_JUMP_RIGHT)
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
            if (movement_state == MovementState.WALL_SLIDE_LEFT)
            {
                movement_state = MovementState.WALL_JUMP_LEFT;
            }
            if (movement_state == MovementState.WALL_SLIDE_RIGHT)
            {
                movement_state = MovementState.WALL_JUMP_RIGHT;
            }
            if (movement_state == MovementState.GROUNDED)
            {
                movement_state = MovementState.JUMPING;
            }
            AudioManager.PlayJumpAudio();
        }
        if (dash_charge && input_actions.Player.Sprint.WasPressedThisFrame() && Time.time > last_dash_time + 0.4f && can_dash)
        {
            last_dash_time = Time.time;
            dash_charge = false;
            if (movement_state == MovementState.GROUNDED)
            {
                dash_charge = true;
            }
            if (movement.x < 0)
            {
                movement_state = MovementState.DASH_LEFT;
            }
            if (movement.x > 0)
            {
                movement_state = MovementState.DASH_RIGHT;
            }
            AudioManager.PlayDashAudio();
        }
        if (movement_state == MovementState.FALLING && input_actions.Player.Jump.WasPressedThisFrame() && can_double_jump && double_jump_charge)
        {
            velocity.y = 10;
            last_jump_time = Time.time;
            movement_state = MovementState.JUMPING;
            double_jump_charge = false;
            AudioManager.PlayDoubleJumpAudio();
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

    public void AddPosition(Vector2 movement)
    {
        rb.MovePosition(rb.position + rb.linearVelocity * Time.fixedDeltaTime + movement);
    }

    public void AddVelocity(Vector2 add)
    {
        Vector2 velocity = rb.linearVelocity;
        velocity += add;
        rb.linearVelocity = velocity;
        if(add.y > 0.01f && movement_state == MovementState.JUMPING)
        {
            movement_state = MovementState.FALLING;
        }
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
        // For PlatformEffector2D
        if(!collision.enabled)
        {
            return;
        }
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
            if (point.normal.y >= 0.99)
            {
                movement_state = MovementState.GROUNDED;
                return;
            }
            if (can_wall_climb)
            {
                if (point.normal.x <= -0.99)
                {
                    movement_state = MovementState.WALL_SLIDE_RIGHT;
                }
                if (point.normal.x >= 0.99)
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
