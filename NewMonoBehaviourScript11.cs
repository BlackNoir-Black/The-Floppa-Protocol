using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Метод для кнопки "Start Game"
    public void LoadGame()
    {
        LoadingManager.sceneToLoad = "Game"; // Имя твоей основной сцены
        SceneManager.LoadScene("Loading");   // Сцена загрузки
    }

    // Метод для кнопки "Menu"
    public void LoadMenu()
    {
        LoadingManager.sceneToLoad = "Menu";
        SceneManager.LoadScene("Loading");
    }

    // Метод для выхода из игры
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Выход из игры");
    }
}