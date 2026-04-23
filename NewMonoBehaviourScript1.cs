using UnityEngine;
using UnityEngine.UI;

public class PlayerStamina2D : MonoBehaviour
{
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrain = 20f;
    public float staminaRegen = 15f;
    public float regenDelay = 1f; // Задержка перед восстановлением

    private float regenTimer = 0f;

    private Canvas canvas;
    private Image staminaBar;
    private Image staminaBarBackground;

    private Color fullColor = Color.green;
    private Color emptyColor = Color.red;

    void Start()
    {
        currentStamina = maxStamina;

        // Canvas
        GameObject canvasGO = new GameObject("StaminaCanvas");
        canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // Фон шкалы
        GameObject bgGO = new GameObject("StaminaBarBackground");
        bgGO.transform.SetParent(canvasGO.transform);
        staminaBarBackground = bgGO.AddComponent<Image>();
        staminaBarBackground.color = Color.black;
        RectTransform bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.05f, 0.9f);
        bgRect.anchorMax = new Vector2(0.35f, 0.95f);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // Сама шкала
        GameObject barGO = new GameObject("StaminaBar");
        barGO.transform.SetParent(canvasGO.transform);
        staminaBar = barGO.AddComponent<Image>();
        staminaBar.color = fullColor;
        RectTransform barRect = barGO.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0.05f, 0.9f);
        barRect.anchorMax = new Vector2(0.35f, 0.95f);
        barRect.offsetMin = Vector2.zero;
        barRect.offsetMax = Vector2.zero;

        staminaBar.type = Image.Type.Filled;
        staminaBar.fillMethod = Image.FillMethod.Horizontal;
        staminaBar.fillOrigin = (int)Image.OriginHorizontal.Right;

        UpdateStaminaUI();
    }

    void Update()
    {
        bool wantsToRun = Input.GetKey(KeyCode.LeftShift);

        // Если стамина закончилась, игрок не может бежать
        bool canRun = currentStamina > 0f;

        if (wantsToRun && canRun)
        {
            // Тратим стамину
            currentStamina -= staminaDrain * Time.deltaTime;
            if (currentStamina < 0f) currentStamina = 0f; // фиксируем ноль
            regenTimer = 0f;
        }
        else
        {
            // Восстановление начинается только если Shift **не удерживается**
            if (!wantsToRun)
            {
                if (regenTimer < regenDelay)
                {
                    regenTimer += Time.deltaTime;
                }
                else if (currentStamina < maxStamina)
                {
                    currentStamina += staminaRegen * Time.deltaTime;
                    if (currentStamina > maxStamina) currentStamina = maxStamina;
                }
            }
        }

        UpdateStaminaUI();
    }

    private void UpdateStaminaUI()
    {
        if (staminaBar != null)
        {
            float fill = currentStamina / maxStamina;
            staminaBar.fillAmount = fill;

            // Плавный переход цвета
            staminaBar.color = Color.Lerp(emptyColor, fullColor, fill);
        }
    }
}