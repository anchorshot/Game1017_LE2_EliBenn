using UnityEngine;

public class UIManager : MonoBehaviour
{
    public void playButton()
    {
        GameManagerSingleton.Instance.Play();
    }
    public void menuButton() 
    {
        GameManagerSingleton.Instance.Pause();
    }
    public void restartButton()
    {
        GameManagerSingleton.Instance.RestartGame();
    }

    public void dieButton()
    {
        GameManagerSingleton.Instance.GameOver();
    }
}
