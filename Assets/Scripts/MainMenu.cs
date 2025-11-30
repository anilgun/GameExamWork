using UnityEngine;
using UnityEngine.SceneManagement; // ? Sahne deðiþtirmek için bu GEREKLÝ

public class MainMenu : MonoBehaviour
{
    // "BAÞLA" 
    public void StartGame()
    {

        SceneManager.LoadScene("SampleScene");
    }

    // "ÇIKIÞ" 
    public void QuitGame()
    {
        Debug.Log("Oyundan Çýkýldý!");
        Application.Quit(); 
    }
}