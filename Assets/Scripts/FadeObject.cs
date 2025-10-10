using UnityEngine;

public class FadeObject : MonoBehaviour
{
    private float remaining_time = 0;

    private void Update()
    {
        remaining_time -= Time.deltaTime;
        if(remaining_time < 0)
        {
            gameObject.SetActive(false);
        }
    }

    public void MoveToPosition(Vector3 position)
    {
        transform.position = position;
    }

    public void ShowForSeconds(float seconds)
    {
        gameObject.SetActive(true);
        remaining_time = seconds;
    }
}
