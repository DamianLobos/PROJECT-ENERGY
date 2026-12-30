
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Victory,
        Defeat
    }

    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        CurrentState = GameState.Playing;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
        if (defeatPanel != null)
        {
            defeatPanel.SetActive(false);
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void WinGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.Victory;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("¡Victoria! Todas las unidades de energía fueron recuperadas.");
    }

    public void LoseGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.Defeat;

        if (defeatPanel != null)
            defeatPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("¡Derrota! Entraste en una zona peligrosa.");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
