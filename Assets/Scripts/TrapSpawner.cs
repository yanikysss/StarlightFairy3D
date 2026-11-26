using UnityEngine;

public class TrapSpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    public GameObject trapPrefab; // Сюда перетащи префаб тучи
    public float spawnInterval = 3f; // Раз в 3 секунды
    public int maxTraps = 5; // Максимум туч на арене одновременно
    public PlanetBounds planetBounds; // Ссылка на границы сферы

    private float timer;
    private int currentTrapCount = 0;

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;
        if (planetBounds == null || trapPrefab == null) return;

        // Таймер спавна
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Проверяем лимит
            if (currentTrapCount < maxTraps)
            {
                SpawnTrap();
            }
        }
    }

    private void SpawnTrap()
    {
        // Генерируем случайную точку на сфере (в радиусе walkableRadius)
        Vector3 planetCenter = planetBounds.GetCenter();
        Vector2 randomCircle = Random.insideUnitCircle.normalized;

        // Формируем направление от центра сферы
        Vector3 randomDirection = new Vector3(randomCircle.x, randomCircle.y, Random.Range(-0.5f, 0.5f)).normalized;

        // Позиция на поверхности сферы
        Vector3 spawnPos = planetCenter + randomDirection * planetBounds.walkableRadius;

        // Создаём тучу
        GameObject newTrap = Instantiate(trapPrefab, spawnPos, Quaternion.identity);

        // Поворачиваем тучу "вверх" относительно центра планеты
        newTrap.transform.up = randomDirection;

        currentTrapCount++;
    }

    // Этот метод можно вызывать, если туча уничтожилась (например, из FairyController)
    public void OnTrapDestroyed()
    {
        currentTrapCount--;
    }
}