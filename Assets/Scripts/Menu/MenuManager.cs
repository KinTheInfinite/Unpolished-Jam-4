using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            return;
        }
        if (EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() != null)
        {
            return;
        }
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void LoadMainScene()
    {
        SceneManager.LoadScene("Testing");
    }
}
