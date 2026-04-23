using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float sprintSpeed = 7f;

    public float maxStamina = 5f;          // максимум стамины
    public float staminaDrain = 1f;        // расход в секунду
    public float staminaRegen = 0.8f;      // восстановление в секунду
    public float regenDelay = 1f;          // задержка перед восстановлением

    private float currentStamina;
    private float regenTimer = 0f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private SpriteRenderer sprite;

    private bool isSprinting;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        currentStamina = maxStamina;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        bool pressD = Keyboard.current.dKey.isPressed;
        bool pressA = Keyboard.current.aKey.isPressed;
        bool pressW = Keyboard.current.wKey.isPressed;
        bool pressS = Keyboard.current.sKey.isPressed;
        bool pressShift = Keyboard.current.leftShiftKey.isPressed;

        float x = (pressD ? 1 : 0) - (pressA ? 1 : 0);
        float y = (pressW ? 1 : 0) - (pressS ? 1 : 0);

        movement = new Vector2(x, y).normalized;

        // Поворот спрайта
        if (pressD)
            sprite.flipX = true;
        if (pressA)
            sprite.flipX = false;

        // --- Спринт с блокировкой при 0 стамине ---
        if (currentStamina <= 0f)
        {
            isSprinting = false; // нельзя спринтовать
        }
        else
        {
            isSprinting = pressShift && movement != Vector2.zero;
        }

        // Расход стамины
        if (isSprinting)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            if (currentStamina < 0f)
                currentStamina = 0f;

            regenTimer = 0f; // сброс таймера восстановления
        }
        else
        {
            // Восстановление стамины только если Shift не удерживается
            if (!pressShift)
            {
                if (regenTimer < regenDelay)
                {
                    regenTimer += Time.deltaTime; // ждём задержку
                }
                else
                {
                    currentStamina += staminaRegen * Time.deltaTime;
                    if (currentStamina > maxStamina)
                        currentStamina = maxStamina;
                }
            }
        }
    }

    void FixedUpdate()
    {
        float currentSpeed = isSprinting ? sprintSpeed : moveSpeed;
        rb.MovePosition(rb.position + movement * currentSpeed * Time.fixedDeltaTime);
    }
}