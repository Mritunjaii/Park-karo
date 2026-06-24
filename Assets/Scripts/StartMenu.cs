using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [SerializeField] GameObject panel;

    [SerializeField] GameController gameController;

    public void PlayGame()
    {
        panel.SetActive(false);
        gameController.StartGame();
    }
    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void MainMenu()
    {
        panel.SetActive(true);
    }
}