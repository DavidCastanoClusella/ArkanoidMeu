using System.Collections.Generic;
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

    public int startLifes = 3;
    public int maxLifes = 9;

    // velocitat de la pilota: puja una mica a cada nivell
    public float ballSpeed = 7f;
    public float ballSpeedPerLevel = 0.5f;
    public float maxBallSpeed = 10f;

    // power-ups
    public float powerUpChance = 0.15f;
    public float powerUpChanceResistant = 0.3f;
    public int extraBalls = 2;
    public int maxBalls = 8;
    public float wideDuration = 10f;
    public float piercingDuration = 8f;

    private int score;

    private int bricksLeft;

    private int level = 1;

    private int lifes = 3;

    private bool levelFinished = false;
    private bool gameOver = false;

    private List<Ball> balls = new List<Ball>();
    private List<PowerUp> powerUps = new List<PowerUp>();
    private Vector3 ballStartPos;
    private Vector3 playerStartPos;
    private Player playerScript;

    private float wideTimer = 0;
    private float piercingTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // partida nova: tot als valors inicials
        score = 0;
        level = 1;
        lifes = startLifes;

        winPanel.SetActive(false);
        losePanel.SetActive(false);

        ballStartPos = ball.transform.position;
        playerStartPos = player.transform.position;
        playerScript = player.GetComponent<Player>();
        balls.Add(ball.GetComponent<Ball>());

        StartLevel();
    }

    // Update is called once per frame
    void Update()
    {
        if (wideTimer > 0)
        {
            wideTimer -= Time.deltaTime;
            if (wideTimer <= 0)
            {
                playerScript.SetWide(false);
            }
        }

        if (piercingTimer > 0)
        {
            piercingTimer -= Time.deltaTime;
            if (piercingTimer <= 0)
            {
                SetPiercing(false);
            }
        }

        scoreText.text = $"Score: {score}";
        lifeText.text = $"Lifes: {lifes}";
        levelText.text = $"Level: {level}";
    }

    private void StartLevel()
    {
        levelFinished = false;
        bricksLeft = bricksManager.CreateLevel(level);

        float speed = Mathf.Min(ballSpeed + ballSpeedPerLevel * (level - 1), maxBallSpeed);
        foreach (Ball b in balls)
        {
            b.speed = speed;
        }
    }

    public bool CanLaunch()
    {
        return !levelFinished && !gameOver;
    }

    public bool IsPiercing()
    {
        return piercingTimer > 0;
    }

    // ---------- Puntuacio ----------

    private void AddScore(int points)
    {
        score += points;

        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("BestScore", score);
        }
    }

    public void BrickDamaged()
    {
        AddScore(5);
    }

    public void BrickDestroyed(Vector3 position, int resistance)
    {
        if (levelFinished || gameOver)
        {
            return;
        }

        AddScore(10 * resistance * level);
        bricksLeft--;

        if (bricksLeft <= 0)
        {
            LevelComplete();
            return;
        }

        float chance = resistance > 1 ? powerUpChanceResistant : powerUpChance;
        if (Random.value < chance)
        {
            SpawnPowerUp(position);
        }
    }

    // ---------- Power-ups ----------

    private void SpawnPowerUp(Vector3 position)
    {
        // la vida extra surt menys que els altres
        PowerUpType type;
        float r = Random.value;
        if (r < 0.3f)
        {
            type = PowerUpType.MultiBall;
        }
        else if (r < 0.6f)
        {
            type = PowerUpType.WidePaddle;
        }
        else if (r < 0.85f)
        {
            type = PowerUpType.PiercingBall;
        }
        else
        {
            type = PowerUpType.ExtraLife;
        }

        Sprite sprite = brickPrefab.GetComponent<SpriteRenderer>().sprite;
        PowerUp p = PowerUp.Create(type, position, sprite);
        powerUps.Add(p);
    }

    public void CollectPowerUp(PowerUpType type)
    {
        if (levelFinished || gameOver)
        {
            return;
        }

        AddScore(50);

        switch (type)
        {
            case PowerUpType.MultiBall:
                SoundManager.Play("powerUp");
                AddBalls();
                break;
            case PowerUpType.ExtraLife:
                SoundManager.Play("extraLife");
                if (lifes < maxLifes)
                {
                    lifes++;
                }
                break;
            case PowerUpType.WidePaddle:
                SoundManager.Play("powerUp");
                // si ja estava actiu, el temps torna a comencar
                wideTimer = wideDuration;
                playerScript.SetWide(true);
                break;
            case PowerUpType.PiercingBall:
                SoundManager.Play("powerUp");
                piercingTimer = piercingDuration;
                SetPiercing(true);
                break;
        }
    }

    private void AddBalls()
    {
        // agafem una pilota que s'estigui movent com a referencia
        Ball reference = null;
        foreach (Ball b in balls)
        {
            if (b.IsMoving())
            {
                reference = b;
                break;
            }
        }
        if (reference == null)
        {
            return;
        }

        Vector2 dir = reference.GetVelocity().normalized;
        if (dir == Vector2.zero)
        {
            dir = Vector2.up;
        }

        for (int i = 0; i < extraBalls; i++)
        {
            if (balls.Count >= maxBalls)
            {
                break;
            }

            GameObject clone = Instantiate(reference.gameObject, reference.transform.position, Quaternion.identity);
            clone.name = "Ball";
            Ball newBall = clone.GetComponent<Ball>();

            // que les pilotes no xoquin entre elles
            Collider2D newCol = clone.GetComponent<Collider2D>();
            foreach (Ball b in balls)
            {
                Physics2D.IgnoreCollision(newCol, b.GetComponent<Collider2D>());
            }

            float angle = (i % 2 == 0) ? 25f : -25f;
            newBall.Launch(Quaternion.Euler(0, 0, angle) * dir);
            balls.Add(newBall);
        }
    }

    private void SetPiercing(bool piercing)
    {
        if (!piercing)
        {
            piercingTimer = 0;
        }

        bricksManager.SetPiercing(piercing);

        // la pilota canvia de color mentre perfora
        Color c = piercing ? new Color(1f, 0.3f, 1f) : Color.white;
        foreach (Ball b in balls)
        {
            b.GetComponent<SpriteRenderer>().color = c;
        }
    }

    private void ResetPowerUps()
    {
        foreach (PowerUp p in powerUps)
        {
            if (p != null)
            {
                Destroy(p.gameObject);
            }
        }
        powerUps.Clear();

        wideTimer = 0;
        playerScript.SetWide(false);
        SetPiercing(false);
    }

    // deixa nomes una pilota (la primera) i esborra la resta
    private Ball KeepOneBall()
    {
        Ball main = balls[0];
        for (int i = 1; i < balls.Count; i++)
        {
            Destroy(balls[i].gameObject);
        }
        balls.Clear();
        balls.Add(main);
        return main;
    }

    // ---------- Pilotes i vides ----------

    public void BallLost(Ball b)
    {
        if (levelFinished || gameOver)
        {
            return;
        }

        // si encara queden altres pilotes no es perd cap vida
        if (balls.Count > 1)
        {
            balls.Remove(b);
            Destroy(b.gameObject);
            return;
        }

        LoseLife();
    }

    public void LoseLife()
    {
        lifes--;
        ResetPowerUps();

        if (lifes <= 0)
        {
            lifes = 0;
            GameOver();
            return;
        }

        SoundManager.Play("loseLife");
        balls[0].reset(ballStartPos);
    }

    private void LevelComplete()
    {
        levelFinished = true;
        AddScore(100 * level);
        PlayerPrefs.Save();

        ResetPowerUps();
        KeepOneBall().Stop();

        SoundManager.Play("levelComplete");
        winPanel.SetActive(true);
    }

    public void NextLevel()
    {
        SoundManager.Play("click");
        winPanel.SetActive(false);
        level++;

        player.transform.position = playerStartPos;
        balls[0].reset(ballStartPos);
        StartLevel();
    }

    private void GameOver()
    {
        gameOver = true;
        PlayerPrefs.Save();

        Ball last = KeepOneBall();
        last.Stop();
        last.gameObject.SetActive(false);
        playerScript.enabled = false;

        SoundManager.Play("gameOver");
        losePanel.SetActive(true);
    }

    public void BackToMenu()
    {
        SoundManager.Play("click");
        SceneManager.LoadScene("Menu");
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }
}
