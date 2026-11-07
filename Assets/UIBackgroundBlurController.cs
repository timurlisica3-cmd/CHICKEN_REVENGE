using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[DisallowMultipleComponent]
public class UIBackgroundBlurController : MonoBehaviour
{
    [Header("Настройки матового стекла")]
    [Range(0f, 20f)][SerializeField] private float blurAmount = 5f;
    [SerializeField] private Color panelTint = new Color(1f, 1f, 1f, 0.2f); // Цвет/затемнение панели

    [Header("Шейдер")]
    [SerializeField] private Shader blurShader;

    private Material customMaterial;
    private Image uiImage;

    private void Awake()
    {
        if (blurShader == null)
        {
            blurShader = Shader.Find("Custom/UIBackgroundBlur");
        }

        uiImage = GetComponent<Image>();

        if (blurShader != null)
        {
            // Создаем уникальный материал для этой панели
            customMaterial = new Material(blurShader);
            uiImage.material = customMaterial;
        }
        else
        {
            Debug.LogError("Не найден шейдер 'Custom/UIBackgroundBlur'!");
        }
    }

    private void Update()
    {
        UpdateMaterialProperties();
    }

    private void OnValidate()
    {
        UpdateMaterialProperties();
    }

    private void UpdateMaterialProperties()
    {
        if (customMaterial != null)
        {
            customMaterial.SetFloat("_BlurSize", blurAmount);
            customMaterial.SetColor("_TintColor", panelTint);
        }
    }

    private void OnDestroy()
    {
        if (customMaterial != null)
        {
            DestroyImmediate(customMaterial);
        }
    }
}