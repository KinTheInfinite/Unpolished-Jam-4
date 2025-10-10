using UnityEngine;

public class TextManager : MonoBehaviour
{
    public static TextManager instance;
    public GameObject checkpoint_text;

    private void Start()
    {
        instance = this;
    }

    public static void ShowCheckpointText(Vector3 position)
    {
        instance.checkpoint_text.transform.position = position + new Vector3(0, 1.5f, 0);
        FadeObject fade = instance.checkpoint_text.GetComponent<FadeObject>();
        fade.ShowForSeconds(6);
    }
}
