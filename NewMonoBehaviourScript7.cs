using UnityEngine;

public class RandomItemSpawnerNoPrefab : MonoBehaviour
{
    public Sprite itemSprite;              // Конкретный образец предмета
    public int amountToSpawn = 5;          // Сколько предметов создать
    public Vector2 spawnAreaSize = new Vector2(10, 5); // Размер области
    public LayerMask groundLayer;          // Слой, на котором можно спавнить
    public float checkRadius = 0.1f;       // Проверка пересечений

    void Start()
    {
        for (int i = 0; i < amountToSpawn; i++)
        {
            SpawnItem(i);
        }
    }

    void SpawnItem(int index)
    {
        for (int attempt = 0; attempt < 50; attempt++)
        {
            // Случайная позиция
            Vector2 randomPos = (Vector2)transform.position + new Vector2(
                Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
                Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2)
            );

            // Raycast вниз, чтобы найти землю
            RaycastHit2D hit = Physics2D.Raycast(randomPos + Vector2.up * 5f, Vector2.down, 10f, groundLayer);

            if (hit.collider != null)
            {
                Vector2 spawnPos = hit.point;

                // Проверка пересечения с другими предметами
                if (!Physics2D.OverlapCircle(spawnPos, checkRadius))
                {
                    // Создаём объект на сцене
                    GameObject item = new GameObject("Item_" + index);

                    // SpriteRenderer с нужным спрайтом
                    SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
                    sr.sprite = itemSprite;

                    // Collider2D и Rigidbody2D
                    BoxCollider2D collider = item.AddComponent<BoxCollider2D>();
                    collider.isTrigger = true;
                    Rigidbody2D rb = item.AddComponent<Rigidbody2D>();
                    rb.bodyType = RigidbodyType2D.Kinematic;

                    // Если есть PickupItem в проекте, добавляем скрипт
                    if (typeof(PickupItem) != null)
                        item.AddComponent<PickupItem>();

                    // Устанавливаем позицию
                    item.transform.position = spawnPos;

                    return;
                }
            }
        }

        Debug.LogWarning("Не удалось найти место для спавна предмета!");
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 1));
    }
}