using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    [SerializeField] private string gameSceneName;
    [SerializeField] private GameObject OptionsCanvas;
    [SerializeField] private GameObject MainCanvas;

    public void Play() {
        SceneManager.LoadScene(gameSceneName);    
    }

    public void Quit() {
        Application.Quit();
    }

    public void Options() {
        MainCanvas.SetActive(false);
        OptionsCanvas.SetActive(true);
    }

    public void ExitOptions() {
        MainCanvas.SetActive(true);
        OptionsCanvas.SetActive(false);
    }
}
