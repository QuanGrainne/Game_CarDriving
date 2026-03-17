using UnityEngine;

public class IntroUI : MonoBehaviour
{
    public GameObject introPanel;

    public void MoIntro()
    {
        introPanel.SetActive(true);
    }

    public void DongIntro()
    {
        introPanel.SetActive(false);
    }
}
