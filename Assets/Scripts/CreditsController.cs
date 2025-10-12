using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsController : MonoBehaviour
{
    public List<FadeObject> text_order = new List<FadeObject>();
    private int index = 0;

    private void Awake()
    {
        text_order[index].ShowForSeconds(5);
    }

    private void FixedUpdate()
    {
        if (text_order[index].GetRemainingTime() < 0)
        {
            index++;
            if(index == text_order.Count - 1)
            {
                text_order[index].ShowForSeconds(float.MaxValue);
            }
            else
            {
                text_order[index].ShowForSeconds(5);
            }
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
