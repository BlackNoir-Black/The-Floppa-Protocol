using UnityEngine;
using UnityEngine.UI;

public class PickupItem : MonoBehaviour
{
    public GameObject hintUI;

    [Header("Sound")]
    // AudioSource нам больше не нужен на самом объекте, будем использовать PlayClipAtPoint
    public AudioClip pickupClip;
    [Range(0, 1)] public float volume = 1.0f; // Можно будет подкрутить громкость в инспекторе

    private bool playerInRange = false;

    private void Start()
    {
        if (hintUI != null)
            hintUI.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // 🔊 Воспроизводим звук в мировой позиции объекта
            if (pickupClip != null)
            {
                // Это создаст временный объект со звуком, который сам удалится после проигрывания
                AudioSource.PlayClipAtPoint(pickupClip, transform.position, volume);
            }

            // Твоя логика сбора
            if (ItemCollector.Instance != null)
            {
                ItemCollector.Instance.AddItem();
            }

            if (hintUI != null)
                hintUI.SetActive(false);

            // Теперь можем удалять мгновенно, звук не прервется!
            Destroy(gameObject); 
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (hintUI != null)
                hintUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (hintUI != null)
                hintUI.SetActive(false);
        }
    }
}