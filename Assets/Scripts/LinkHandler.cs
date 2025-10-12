using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class LinkHandler : MonoBehaviour, IPointerClickHandler
{
    private TMP_Text text;

    private void Start()
    {
        text = GetComponent<TMP_Text>();
    }

    public void OnPointerClick(PointerEventData event_data)
    {
        Vector3 mouse_position = new Vector3(event_data.position.x, event_data.position.y, 0);

        int index = TMP_TextUtilities.FindIntersectingLink(text, mouse_position, event_data.pressEventCamera);

        if(index == -1)
        {
            return;
        }

        TMP_LinkInfo info = text.textInfo.linkInfo[index];

        if(info.GetLinkID().Equals("Painted"))
        {
            Application.OpenURL("https://edermunizz.itch.io/free-pixel-art-plataformer-painted-style");
        }
        if (info.GetLinkID().Equals("Brackey"))
        {
            Application.OpenURL("https://brackeysgames.itch.io/brackeys-platformer-bundle");
        }
        if (info.GetLinkID().Equals("Tim"))
        {
            Application.OpenURL("https://dani-maccari.itch.io/player-animations-tim");
        }
    }
}
