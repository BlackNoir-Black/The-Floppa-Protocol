using UnityEngine;

public class MenuCameraShake : MonoBehaviour
{
    public float speed = 1.0f;
    public float amount = 0.05f;

    private Vector3 startPos;

    void Start()
    {
        // Запоминаем позицию камеры ПЕРЕД началом качания
        startPos = transform.position;
    }

    void LateUpdate() // Используем LateUpdate, чтобы качание было после всех просчетов
    {
        // Используем Sin и Cos для кругового плавного движения
        float x = Mathf.Sin(Time.time * speed) * amount;
        float y = Mathf.Cos(Time.time * speed * 0.7f) * amount;

        // Возвращаем камеру в старт и прибавляем смещение
        transform.position = new Vector3(startPos.x + x, startPos.y + y, startPos.z);
    }
}