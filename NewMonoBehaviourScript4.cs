using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealthNew : MonoBehaviour
{
    public Button restartButton;

    void Start()
    {
        if (restartButton != null)
            restartButton.gameObject.SetActive(false);
    }

    public void Die()
    {
        gameObject.SetActive(false);

        if (restartButton != null)
            restartButton.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}