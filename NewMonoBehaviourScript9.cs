using UnityEngine;
using System.Collections.Generic;

public class SpawnOnUniquePoints : MonoBehaviour
{
    public GameObject itemPrefab;       // Префаб предмета
    public Transform[] spawnPoints;     // Массив точек спавна
    public int amountToSpawn = 5;       // Сколько предметов создать

    void Start()
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("Нет точек спавна!");
            return;
        }

        // Ограничиваем количество предметов, чтобы не больше точек
        int spawnCount = Mathf.Min(amountToSpawn, spawnPoints.Length);

        // Создаём список доступных точек
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        for (int i = 0; i < spawnCount; i++)
        {
            // Выбираем случайную точку из оставшихся
            int index = Random.Range(0, availablePoints.Count);
            Transform spawnPoint = availablePoints[index];

            // Спавним предмет
            Instantiate(itemPrefab, spawnPoint.position, Quaternion.identity);

            // Убираем эту точку, чтобы больше не использовать
            availablePoints.RemoveAt(index);
        }
    }
}