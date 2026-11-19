using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public GameObject brickPrefab;

    public BricksManager bricksManager;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject ball;
    public GameObject player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI lifeText;

    private int numBricks;

    private int score;

    private int numBricksDestroyed;

    private int level = 0;
    
    private bool hasWon = false;

    private int lifes = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = PlayerPrefs.GetInt("level", level);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        numBricks = bricksManager.Rows * bricksManager.Columns;
        numBricksDestroyed = 0;
        score = 0;
        levelText.text = $"Level: {level}";
        
    }

    // Update is called once per frame
    void Update()
    {
        if (numBricksDestroyed == numBricks && !hasWon)
        {
            hasWon = true;
            winPanel.SetActive(true);
            StopGame();
        }

        if (lifes == 0)
        {
            losePanel.SetActive(true);
            StopGame();
            level = 0;
            PlayerPrefs.SetInt("level", level);
            PlayerPrefs.Save();
        }
        
        scoreText.text = $"Score: {score}";
        lifeText.text = $"Lifes: {lifes}";
        
    }

    public void AddDestroyedBrick()
    {
        numBricksDestroyed++;
    }
    public void AddScore()
    {
        score++;
    }

    private void StopGame()
    {
        Destroy(ball);
        Destroy(player);
        level++;
        PlayerPrefs.SetInt("level", level);
        PlayerPrefs.Save();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoseLife()
    {
        lifes--;
    }
}
