using Unity.VisualScripting;
using UnityEngine;

public class GameManagerSingleton : MonoBehaviour
{
    public static GameManagerSingleton Instance { get; private set; }
    public GameState currentGameState { get; private set; }

    [SerializeField] private PlayerController player;
    [SerializeField] private Transform playerStartPoint;

    private Vector3 playerStartPosition;

    public enum GameState
    {
        Menu,
        Playing,
        GameOver
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        playerStartPosition = playerStartPoint.position;
        SetState(GameState.Playing);
    }

    public void SetState(GameState newState)
    {
        currentGameState = newState;

        switch (currentGameState)
        {
            case GameState.Menu:
                Time.timeScale = 0f;
                break;

            case GameState.Playing:
                Time.timeScale = 1f;
                break;
            case GameState.GameOver:
                RestartGame();
                break;
        }
    }
    public void Play()
    {
        SetState(GameState.Playing);
    }
    public void Pause()
    {
        SetState(GameState.Menu);
    }
    public void GameOver()
    {
        SetState(GameState.GameOver);
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;

        player.transform.position = playerStartPosition;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

}
