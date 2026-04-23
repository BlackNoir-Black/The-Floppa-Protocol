using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Настройки")]
    public string menuSceneName = "Menu";

    [Header("Игровые флаги")]
    public bool isDead = false;

    private MonoBehaviour[] playerScripts;
    private bool showDeathButton = false; // показывать кнопку после смерти

    void Start()
    {
        // Получаем все скрипты игрока
        playerScripts = GetComponents<MonoBehaviour>();
    }

    // Метод, который вызывается при смерти
    public void Die()
    {
        if (isDead) return;

        isDead = true;

        // Отключаем управление игроком
        foreach (MonoBehaviour script in playerScripts)
        {
            if (script != this) script.enabled = false;
        }

        Debug.Log("Игрок умер!");

        // Показать кнопку
        showDeathButton = true;

        // Приостановить игру, если хочешь
        Time.timeScale = 0f;
    }

    // Этот метод должен вызываться при столкновении с врагом
    public void OnEnemyCollision()
    {
        Die();
    }

    // Для теста: смерть по клавише K
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) Die();
    }

    // Рисуем кнопку через OnGUI
    void OnGUI()
    {
        if (showDeathButton)
        {
            // Создаем кнопку в центре экрана
            float width = 200;
            float height = 60;
            float x = (Screen.width - width) / 2;
            float y = (Screen.height - height) / 2;

            if (GUI.Button(new Rect(x, y, width, height), "Вернуться в меню"))
            {
                // Возобновляем время и переходим в меню
                Time.timeScale = 1f;
                SceneManager.LoadScene(menuSceneName);
            }
        }
    }
}