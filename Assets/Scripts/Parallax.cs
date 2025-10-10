using UnityEngine;

public class Parallax : MonoBehaviour
{
    private Vector3 starting_position = new Vector3(0, 0, 0);
    public float x_multiplier = 0.9f;
    public float y_multiplier = 0.99f;

    private void Awake()
    {
        starting_position = transform.position;
    }

    // Late Update so we follow the camera properly
    private void LateUpdate()
    {
        Vector3 position = starting_position;
        position.x = Camera.main.transform.position.x * x_multiplier;
        position.y = Camera.main.transform.position.y * y_multiplier;
        position.z = starting_position.z;
        transform.position = position;
    }
}
