using UnityEngine;

public class GameManager : MonoBehaviour
{

    public GameObject brickPrefab;

    public BricksManager bricksManager;
    public GameObject winPanel;
    public Ball ball;
    public GameObject player;

    private int numBricks;

    private int numBricksDestroyed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        winPanel.SetActive(false);
        numBricks = bricksManager.Rows * bricksManager.Columns;
        numBricksDestroyed = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (numBricksDestroyed == numBricks)
        {
            winPanel.SetActive(true);
            ball.reset();
        }
    }

    public void AddDestroyedBrick()
    {
        numBricksDestroyed++;
    }
    
    
    
    
}
