using UnityEngine;
using UnityEngine.SceneManagement;

public class Farhan_MainMenu : MonoBehaviour
{
    public string nextScene = "Synopsis";

    public void Play()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void Quit()
    {
        Application.Quit();
    }
}