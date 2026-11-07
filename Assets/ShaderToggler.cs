using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ShaderToggler : MonoBehaviour
{
    // Статический флаг, который сохраняется в памяти при смене любых сцен
    private static bool isStandardActiveGlobal = false;
    private static Dictionary<Material, Shader> originalShaders = new Dictionary<Material, Shader>();

    [Header("Настройки для текущей сцены")]
    [SerializeField] private Toggle uiToggle;

    // Сюда перетаскиваем файлы материалов (.mat) прямо из папки Project на каждой сцене
    [SerializeField] private List<Material> targetMaterials;

    private Shader targetShader;
    private bool isReadyToWork = false;

    void Awake()
    {
        // Ищем базовый шейдер для HDRP
        targetShader = Shader.Find("HDRP/Lit");
        if (targetShader == null)
        {
            targetShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        }

        // Запоминаем оригинальные шейдеры только один раз за все время
        if (targetMaterials != null)
        {
            foreach (var mat in targetMaterials)
            {
                if (mat != null && !originalShaders.ContainsKey(mat))
                {
                    originalShaders.Add(mat, mat.shader);
                }
            }
        }
    }

    void Start()
    {
        if (uiToggle != null)
        {
            uiToggle.onValueChanged.RemoveAllListeners();

            // Принудительно выставляем Toggle в глобально сохраненное состояние
            uiToggle.isOn = isStandardActiveGlobal;

            uiToggle.onValueChanged.AddListener(OnToggleChanged);
        }

        // Запускаем небольшую задержку для защиты от ложного старта UI
        StartCoroutine(EnableScriptDelayed());
    }

    System.Collections.IEnumerator EnableScriptDelayed()
    {
        yield return new WaitForEndOfFrame();
        isReadyToWork = true;

        // Принудительно применяем актуальное состояние шейдеров при старте сцены
        ApplyShaderState(isStandardActiveGlobal);
    }

    private void OnToggleChanged(bool isStandard)
    {
        if (!isReadyToWork) return;

        // Запоминаем выбор глобально (переживет смену сцены)
        isStandardActiveGlobal = isStandard;

        ApplyShaderState(isStandardActiveGlobal);
    }

    private void ApplyShaderState(bool isStandard)
    {
        if (targetMaterials == null || targetShader == null) return;

        foreach (var mat in targetMaterials)
        {
            if (mat == null) continue;

            if (isStandard)
            {
                mat.shader = targetShader;
            }
            else
            {
                if (originalShaders.ContainsKey(mat) && originalShaders[mat] != null)
                {
                    mat.shader = originalShaders[mat];
                }
            }

#if UNITY_PIPELINE_HD
            UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(mat);
#endif
        }
    }

    // Сброс файлов на жестком диске происходит СТРОГО при нажатии кнопки Stop Play Mode
    void OnApplicationQuit()
    {
        RestoreShadersGlobal();
    }

    void OnDestroy()
    {
        if (uiToggle != null)
        {
            uiToggle.onValueChanged.RemoveListener(OnToggleChanged);
        }
    }

    private static void RestoreShadersGlobal()
    {
        if (originalShaders == null) return;

        foreach (var kvp in originalShaders)
        {
            if (kvp.Key != null && kvp.Value != null)
            {
                kvp.Key.shader = kvp.Value;
            }
        }

        // Очищаем словарь при выходе из игры
        originalShaders.Clear();
        isStandardActiveGlobal = false;
    }
}