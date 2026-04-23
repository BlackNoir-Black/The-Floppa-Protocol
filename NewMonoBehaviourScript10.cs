using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    // Сцена, которую нужно загрузить
    public static string sceneToLoad;

    // Полоса прогресса (опционально)
    public Slider progressBar;

    // Текст загрузки (опционально)
    public Text loadingText;

    // Кнопка для запуска загрузки
    public Button startButton;

    private AsyncOperation operation;

    void Start()
    {
        // Если сцена не установлена, используем Game по умолчанию
        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("sceneToLoad не установлен, загружаем сцену по умолчанию 'Game'.");
            sceneToLoad = "Game";
        }

        // Если есть кнопка, ждем её нажатия
        if (startButton != null)
        {
            startButton.gameObject.SetActive(true); // показываем кнопку
            startButton.onClick.AddListener(StartLoading);
        }
        else
        {
            // Если кнопки нет — сразу запускаем загрузку
            StartLoading();
        }
    }

    // Метод запуска асинхронной загрузки
    public void StartLoading()
    {
        // Скрываем кнопку
        if (startButton != null)
            startButton.gameObject.SetActive(false);

        // Запускаем корутину
        StartCoroutine(LoadAsync());
    }

    IEnumerator LoadAsync()
    {
        operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // Обновляем полосу прогресса
            if (progressBar != null)
                progressBar.value = progress;

            // Обновляем текст
            if (loadingText != null)
                loadingText.text = $"Loading... {Mathf.RoundToInt(progress * 100)}%";

            // Когда прогресс >= 0.9, даём небольшую паузу
            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.5f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}