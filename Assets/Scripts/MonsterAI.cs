using UnityEngine;

public class DebugMonsterAI : MonoBehaviour
{
    private Transform player;
    public float speed = 3f;

    void Start()
    {
        Debug.Log($"[Монстр] Скрипт запустился на объекте: {gameObject.name}");
        FindPlayer();
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayer();
            return;
        }

        // Вычисляем расстояние
        float distance = Vector3.Distance(transform.position, player.position);

        // Лог каждые 2 секунды, чтобы не спамить, но видеть, что скрипт "жив"
        if (Time.frameCount % 120 == 0)
        {
            Debug.Log($"[Монстр] Я жив. Дистанция до игрока: {distance} метров. Моя позиция: {transform.position}");
        }

        // Движение НАПРЯМУЮ сквозь стены (для теста!)
        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;

        transform.position += dir * speed * Time.deltaTime;
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            Debug.Log($"[Монстр] Игрок успешно НАЙДЕН по тегу 'Player'! Его имя: {playerObj.name}");
        }
        else
        {
            // Если по тегу не нашли, пытаемся найти по имени объекта
            GameObject backupPlayer = GameObject.Find("Player");
            if (backupPlayer != null)
            {
                player = backupPlayer.transform;
                Debug.Log($"[Монстр] Тег 'Player' не найден, но я нашёл объект по имени 'Player'!");
            }
            else if (Time.frameCount % 120 == 0)
            {
                Debug.LogError("[Монстр] КРИТИЧЕСКАЯ ОШИБКА: Я вообще не могу найти игрока на сцене! Проверь тег или имя игрока!");
            }
        }
    }
}