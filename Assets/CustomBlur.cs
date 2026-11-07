using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class CustomBlur : MonoBehaviour
{
    [Header("Настройки размытия")]
    [Range(1, 10)][SerializeField] private int iterations = 4; // Количество проходов
    [Range(1f, 8f)][SerializeField] private float downsample = 2f; // Оптимизация разрешения
    [Range(0.5f, 5f)][SerializeField] private float blurSize = 1f; // Расстояние размытия

    [Header("Материал")]
    [SerializeField] private Shader blurShader;
    private Material blurMaterial;

    private void OnEnable()
    {
        if (blurShader == null)
        {
            blurShader = Shader.Find("Hidden/CustomBlurShader");
        }
    }

    private void OnDisable()
    {
        if (blurMaterial != null)
        {
            DestroyImmediate(blurMaterial);
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (blurShader == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        if (blurMaterial == null)
        {
            blurMaterial = new Material(blurShader);
        }

        // Вычисляем уменьшенный размер текстуры
        int width = Mathf.Max(1, Mathf.RoundToInt(source.width / downsample));
        int height = Mathf.Max(1, Mathf.RoundToInt(source.height / downsample));

        // Выделяем первую временную текстуру
        RenderTexture buffer1 = RenderTexture.GetTemporary(width, height, 0, source.format);
        buffer1.filterMode = FilterMode.Bilinear;

        // Копируем экран в уменьшенный буфер
        Graphics.Blit(source, buffer1);

        // Поочередно размываем картинку из одного буфера в другой
        for (int i = 0; i < iterations; i++)
        {
            RenderTexture buffer2 = RenderTexture.GetTemporary(width, height, 0, source.format);
            buffer2.filterMode = FilterMode.Bilinear;

            // Передаем динамический шаг размытия в шейдер
            blurMaterial.SetFloat("_Offset", blurSize * (i + 1));

            // Прогоняем через шейдер
            Graphics.Blit(buffer1, buffer2, blurMaterial);

            // Освобождаем старый буфер
            RenderTexture.ReleaseTemporary(buffer1);
            buffer1 = buffer2;
        }

        // Выводим финальный результат на экран
        Graphics.Blit(buffer1, destination);

        // Полностью освобождаем память
        RenderTexture.ReleaseTemporary(buffer1);
    }
}