using UnityEngine;

public class MapBoundsCalculator : MonoBehaviour
{
    void Start()
    {
        // Находим все спрайты на сцене
        SpriteRenderer[] sprites = FindObjectsOfType<SpriteRenderer>();

        if (sprites.Length == 0)
        {
            Debug.Log("На сцене нет спрайтов!");
            return;
        }

        // Инициализация границ первой спрайтом
        Bounds bounds = sprites[0].bounds;

        // Объединяем все спрайты
        foreach (var sr in sprites)
        {
            bounds.Encapsulate(sr.bounds);
        }

        Debug.Log("Размер карты в юнитах: " + bounds.size);
        Debug.Log("Центр карты: " + bounds.center);
    }
}