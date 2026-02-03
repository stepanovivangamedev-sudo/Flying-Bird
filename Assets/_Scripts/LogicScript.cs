using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class LogicScript : MonoBehaviour
{
    [Header("UI Components")]
    [Tooltip("The TextMeshPro component that displays the score.")]
    public TextMeshProUGUI scoreText;

    [Tooltip("The Game Over panel (GameObject) to enable when the player dies.")]
    public GameObject gameOverScreen;

    [Header("Game State")]
    [Tooltip("The player's current score.")]
    public int playerScore;

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        // Add the new points to the existing score
        playerScore += scoreToAdd;

        // Convert the integer score to a string and update the UI text
        scoreText.text = playerScore.ToString();
    }

    public void restartGame()
    {
        // Look up the name of the current scene and reload it from scratch
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        // Safety check: ensure the screen is actually assigned in Inspector
        if (gameOverScreen != null)
        {
            // Turn on the Game Over UI object
            gameOverScreen.SetActive(true);
        }
    }
}