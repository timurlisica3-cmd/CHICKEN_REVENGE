using UnityEngine;

public class BlobShadowController : MonoBehaviour
{
    [Header("Ссылки на компоненты")]
    [Tooltip("Перетащите сюда ваш Quad тени")]
    [SerializeField] private Transform shadowTransform;
    [Tooltip("Материал тени (нужен для изменения прозрачности при прыжке)")]
    [SerializeField] private MeshRenderer shadowRenderer;

    [Header("Настройки луча и слоев")]
    [Tooltip("Слой земли, на который проецируется тень")]
    [SerializeField] private LayerMask groundLayer;
    [Tooltip("Максимальное расстояние, на котором видна тень")]
    [SerializeField] private float maxShadowDistance = 10f;

    [Header("Настройки масштаба и прозрачности")]
    [Tooltip("Базовый размер тени, когда персонаж стоит на земле")]
    [SerializeField] private Vector3 baseShadowScale = new Vector3(1f, 1f, 1f);
    [Tooltip("На сколько процентов тень уменьшается на максимальной высоте прыжка (0.2 = уменьшится до 20%)")]
    [SerializeField] private float minScaleFactor = 0.3f;
    [Tooltip("Минимальная прозрачность тени в воздухе (0 = полностью исчезнет, 1 = останется яркой)")]
    [SerializeField] private float minAlphaFactor = 0.1f;

    private Material shadowMaterial;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // Для URP. Для Built-in используйте "_Color"

    private void Start()
    {
        // Кэшируем материал во избежание утечек памяти при вызове .material
        if (shadowRenderer != null)
        {
            shadowMaterial = shadowRenderer.material;
        }
    }

    private void LateUpdate()
    {
        if (shadowTransform == null) return;

        // Пускаем луч из центра персонажа строго вниз
        Ray ray = new Ray(transform.position, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxShadowDistance, groundLayer))
        {
            // Включаем тень, если она была выключена
            if (!shadowTransform.gameObject.activeSelf)
                shadowTransform.gameObject.SetActive(true);

            // Сдвигаем плоскость тени ровно в точку столкновения с землей + крошечный отступ вверх (0.01), чтобы избежать Z-fighting (мерцания текстур)
            shadowTransform.position = hit.point + Vector3.up * 0.01f;

            // Вычисляем текущую высоту персонажа над землей
            float currentHeight = hit.distance;

            // Нормализуем высоту от 0 (на земле) до 1 (на максимальной высоте или выше)
            float heightRatio = Mathf.Clamp01(currentHeight / maxShadowDistance);

            // 1. Изменяем размер тени в зависимости от высоты
            float currentScale = Mathf.Lerp(1f, minScaleFactor, heightRatio);
            shadowTransform.localScale = baseShadowScale * currentScale;

            // 2. Изменяем прозрачность тени в зависимости от высоты
            if (shadowMaterial != null)
            {
                Color color = shadowMaterial.GetColor(BaseColorId);
                color.a = Mathf.Lerp(1f, minAlphaFactor, heightRatio);
                shadowMaterial.SetColor(BaseColorId, color);
            }
        }
        else
        {
            // Если под персонажем бездна (выше maxShadowDistance) — просто выключаем тень
            if (shadowTransform.gameObject.activeSelf)
                shadowTransform.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        // Обязательно очищаем созданный экземпляр материала при уничтожении объекта
        if (shadowMaterial != null)
        {
            Destroy(shadowMaterial);
        }
    }
}