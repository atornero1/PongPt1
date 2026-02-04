using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Score Settings")]
    public int winScore = 11;
    private int leftScore = 0;
    private int rightScore = 0;

    [Header("UI References")]
    public TextMeshProUGUI leftScoreText;
    public TextMeshProUGUI rightScoreText;
    public TextMeshProUGUI winText;

    [HideInInspector] public bool gameOver = false;

    private BallMovement ball;
    private MonoBehaviour[] paddleScripts;

    private void Awake()
    {
        ball = FindFirstObjectByType<BallMovement>();
        
        // will be used to disable the paddles at game over to keep things from moving
        GameObject[] paddles = GameObject.FindGameObjectsWithTag("Paddle");
        paddleScripts = new MonoBehaviour[paddles.Length];
        for (int i = 0; i < paddles.Length; i++)
        {
            paddleScripts[i] = paddles[i].GetComponent<MonoBehaviour>();
        }
    }

    private void Start()
    {
        UpdateScoreUI();
        winText.gameObject.SetActive(false);
    }

    public void LeftPlayerScores()
    {
        if (gameOver) return;
        leftScore++;
        // Logs score and winner to console
        Debug.Log($"Left Player Scores! {leftScore} - {rightScore}"); 
        UpdateScoreUI();
        CheckWin("Left");
    }

    public void RightPlayerScores()
    {
        if (gameOver) return;
        rightScore++;
        Debug.Log($"Right Player Scores! {leftScore} - {rightScore}"); 
        UpdateScoreUI();
        CheckWin("Right");
    }

    void UpdateScoreUI()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }

    void CheckWin(string winnerName)
    {
        // checks if score isnt over the winscore of 11
        if (leftScore >= winScore || rightScore >= winScore)
        {
            EndGame($"Game Over — {winnerName} Paddle Wins!");
        }
    }

    void EndGame(string message)
    {
        gameOver = true;
        Debug.Log(message); 
        ball?.StopBall();

        // stops movement for both paddles when the game ends
        foreach (var script in paddleScripts)
        {
            if (script != null) script.enabled = false;
        }

        winText.text = message;
        winText.gameObject.SetActive(true);

        // Score is reset
        leftScore = 0;
        rightScore = 0;
    }
}