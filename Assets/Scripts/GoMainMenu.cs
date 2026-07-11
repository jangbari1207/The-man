using UnityEngine;

public class GoMainMenu : MonoBehaviour
{
    public void GoToMainMenu()
    {
        StartCoroutine(MainMenu.instance.LoadSceneWithDelay("MainStart", 1.0f));
    }
}
