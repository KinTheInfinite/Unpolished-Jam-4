using UnityEngine;

public class MovingGoal : MonoBehaviour
{
    public MovementMode movement_mode;
    public float speed_or_time;
    public float stop_time;

    public enum MovementMode
    {
        Time,
        Speed,
    }

    public bool MovesByTime()
    {
        return (movement_mode == MovementMode.Time);
    }

    public bool MovesBySpeed()
    {
        return (movement_mode == MovementMode.Speed);
    }
}
