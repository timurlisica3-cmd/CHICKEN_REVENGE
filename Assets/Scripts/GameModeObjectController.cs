using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameModeObjectController : MonoBehaviour
{
    [Header("Настройки видимости")]
    [Tooltip("В каких режимах этот объект ДОЛЖЕН быть виден?")]
    [SerializeField] private List<GameMode> visibleInModes;

    private GameModeSelectionMenu menu;

    private void Awake()
    {
        menu = Object.FindFirstObjectByType<GameModeSelectionMenu>();
    }

    private void OnEnable()
    {
        if (menu != null)
        {
            menu.OnGameModeSelected += UpdateVisibility;
            // Запускаем безопасную проверку в следующем кадре
            StartCoroutine(CheckVisibilityNextFrame());
        }
    }

    private void OnDisable()
    {
        if (menu != null)
        {
            menu.OnGameModeSelected -= UpdateVisibility;
        }
    }

    private IEnumerator CheckVisibilityNextFrame()
    {
        // Пропускаем один кадр, чтобы меню гарантированно вызвало свой Start()
        yield return null;

        // Так как мы не знаем текущий режим из меню, по умолчанию 
        // считаем, что включился PvP (как у вас прописано в Start меню)
        // Если это не так, первая же кнопка в меню всё исправит.
        UpdateVisibility(GameMode.PvP);
    }

    private void UpdateVisibility(GameMode selectedMode)
    {
        bool shouldBeVisible = visibleInModes.Contains(selectedMode);
        gameObject.SetActive(shouldBeVisible);
    }
}