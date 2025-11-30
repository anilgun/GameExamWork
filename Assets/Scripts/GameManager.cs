using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public GameObject gameOverPanel;


    public GameObject winPanel;

    void Start()
    {
        // Baþlangýçta tüm panellerin kapalý olduðundan emin ol
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    // "Oyun Bitti"
    public void ShowGameOverScreen()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    // ? YENÝ: "Kazandýn" 
    public void ShowWinScreen()
    {
        if (winPanel != null)
            winPanel.SetActive(true);

        Time.timeScale = 0f; // Oyunu durdur
    }

    // "Tekrar Oyna" Butonu
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // "Çýkýþ" Butonu
    public void ExitGame()
    {
        Debug.Log("Oyundan Çýkýldý!");
        Application.Quit();
    }
}