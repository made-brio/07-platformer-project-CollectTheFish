using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StorySettings : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject storyPanel;

    public void UnShowStoryPanel()
    {
        storyPanel.SetActive(false);
    }

    public void ShowLosePanel()
    {
        storyPanel.SetActive(true);
    }
}
