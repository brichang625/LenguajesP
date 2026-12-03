using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private AudioSource backgroundMusic;

    private bool gameOver;
    private float previousTimeScale;

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        if (backgroundMusic)
            backgroundMusic.Stop();
    }

    private void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
            RestartGame();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    private void OnDestroy()
    {
        if (gameOver)
            Time.timeScale = previousTimeScale;
    }
}
