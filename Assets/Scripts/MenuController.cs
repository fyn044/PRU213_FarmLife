using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject tutorialPanel; // Cửa sổ Inspector sẽ hiện thêm ô này

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void OpenTutorial() // Hàm để MỞ bảng hướng dẫn
    {
        tutorialPanel.SetActive(true);
    }

    public void CloseTutorial() // Hàm để ĐÓNG bảng hướng dẫn
    {
        tutorialPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Đã thoát game!");
        Application.Quit();
    }
}