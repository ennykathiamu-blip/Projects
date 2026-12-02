using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void LoadLevel1()
    {
        PlayerPrefs.SetInt("SelectedLevel", 1);
        SceneManager.LoadScene("Scenes/SampleScene");
    }

    public void LoadLevel2()
    {
        PlayerPrefs.SetInt("SelectedLevel", 2);
        SceneManager.LoadScene("Scenes/SampleScene");
    }

    public void LoadLevel3()
    {
        PlayerPrefs.SetInt("SelectedLevel", 3);
        SceneManager.LoadScene("Scenes/SampleScene");
    }

    public void LoadLevel4()
    {
        PlayerPrefs.SetInt("SelectedLevel", 4);
        SceneManager.LoadScene("Scenes/SampleScene");
    }

    public void LoadLevel5()
    {
        PlayerPrefs.SetInt("SelectedLevel", 5);
        SceneManager.LoadScene("Scenes/SampleScene");
    }

    public void QuitGame()
    {
        Application.Quit();

        // For testing in Unity Editor
        Debug.Log("Game Closed");
    }
}
