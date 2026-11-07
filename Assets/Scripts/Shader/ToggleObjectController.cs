using UnityEngine;
using UnityEngine.UI; // Обязательно для работы с UI

public class ToggleObjectController : MonoBehaviour
{
    [SerializeField] private Toggle myToggle;     // Ссылка на ваш Toggle
    [SerializeField] private GameObject targetObject; // Объект, который скрываем/показываем

    private void Start()
    {
        // Подписываемся на изменение значения Toggle
        myToggle.onValueChanged.AddListener(OnToggleChanged);

        // Устанавливаем начальное состояние объекта в соответствии с галочкой
        OnToggleChanged(myToggle.isOn);
    }

    private void OnToggleChanged(bool value)
    {
        if (targetObject != null)
        {
            targetObject.SetActive(value);
        }
    }

    private void OnDestroy()
    {
        // Отписываемся от события при уничтожении объекта
        myToggle.onValueChanged.RemoveListener(OnToggleChanged);
    }
}