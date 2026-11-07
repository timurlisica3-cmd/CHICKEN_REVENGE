using UnityEngine;

public class FlickeringLight : MonoBehaviour
{
    private Light targetLight;

    [Header("Настройки мигания")]
    public float minTime = 0.05f;       // Минимальное время между сменой состояния
    public float maxTime = 0.4f;        // Максимальное время
    [Range(0f, 1f)]
    public float flickerChance = 0.08f; // Шанс, что лампа начнет мигать (8%)

    private float nextFlickerTime;
    private bool isFlickering = false;

    void Start()
    {
        // Ищем компонент света в самом объекте или его детях
        targetLight = GetComponentInChildren<Light>();

        // Решаем, будет ли конкретно ЭТА лампа поломанной и мигающей
        isFlickering = Random.value < flickerChance;
    }

    void Update()
    {
        if (!isFlickering || targetLight == null) return;

        // Если пришло время изменить состояние света
        if (Time.time >= nextFlickerTime)
        {
            // Включаем или выключаем свет случайным образом
            targetLight.enabled = !targetLight.enabled;

            // Назначаем случайное время до следующего щелчка
            nextFlickerTime = Time.time + Random.Range(minTime, maxTime);
        }
    }
}