using TMPro;
using UnityEngine;    
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public Button restartButton;
    public Button quitButton;

    [Header("Win Panel")]
    public GameObject winPanel;
    public Button restartButton1;
    public Button quitButton2;

    [Header("Key Stuff")]
    public TextMeshProUGUI keyStatusText;
    public GameObject endgamePanel;
    public int currentGems = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentGems = 0;

        restartButton.onClick.AddListener(RestartGame);
        quitButton.onClick.AddListener(QuitGame);

        restartButton1.onClick.AddListener(RestartGame);
        quitButton2.onClick.AddListener(QuitGame);

        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
        endgamePanel.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void UpdateGemUI()
    {
        if (keyStatusText != null)
        {
            keyStatusText.text = currentGems + "/3 Gems";
        }

        if (currentGems == 3)
        {
            endgamePanel.SetActive(true);
        }
    }

    public void WinGame()
    {
        Time.timeScale = 0f;
        Debug.Log("You won!");
        winPanel.SetActive(true);
    }

    public void GameOver()
    {
        // Pause game
        Time.timeScale = 0f;
        Debug.Log("You Died!");
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        // Resume Time
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        // Resume Time
        Time.timeScale = 1f;

        // Quit Unity Game for deployment
        Application.Quit();

        // Quitting in Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}