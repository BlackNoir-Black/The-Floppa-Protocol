using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ItemCollector : MonoBehaviour
{
    public static ItemCollector Instance;

    [Header("Сбор предметов")]
    public int totalItems = 10;        // Нужно собрать 10 предметов
    private int collectedItems = 0;

    [Header("UI")]
    public Text counterText;            // Поле для UI текста
    public Text messageText;            // Поле для уведомления, например "Вы собрали все предметы!"

    [Header("Меню")]
    public string menuSceneName = "Menu"; // Название сцены меню
    public float delayBeforeMenu = 1f;    // Задержка перед переходом в меню

    private void Awake()
    {
        // Singleton на сцене
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateUI();

        // Если есть поле для сообщений, прячем его
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    public void AddItem()
    {
        collectedItems++;
        Debug.Log("Собрали предмет! Текущий счёт: " + collectedItems);
        UpdateUI();

        if (collectedItems >= totalItems)
        {
            Debug.Log("Все предметы собраны!");
            StartCoroutine(ShowMessageAndGoToMenu());
        }
    }

    private void UpdateUI()
    {
        if (counterText != null)
        {
            counterText.text = "Собрано: " + collectedItems + " / " + totalItems;
        }
    }

    private IEnumerator ShowMessageAndGoToMenu()
    {
        // Показываем сообщение игроку
        if (messageText != null)
        {
            messageText.text = "Вы собрали все предметы!";
            messageText.gameObject.SetActive(true);
        }

        // Ждём задержку
        yield return new WaitForSeconds(delayBeforeMenu);

        // Загружаем сцену меню
        SceneManager.LoadScene(menuSceneName);
    }
}