using UnityEngine;

public class SpellProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;
    public PlanetBounds planetBounds;

    private Vector3 moveDirection;

    public void Setup(Vector3 direction)
    {
        if (direction == Vector3.zero) direction = Vector3.forward;
        moveDirection = direction.normalized;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Если ссылки нет - ищем её на сцене (это решит проблему с префабом)
        if (planetBounds == null)
        {
            planetBounds = FindFirstObjectByType<PlanetBounds>();
        }

        if (planetBounds == null) return; // Если на сцене вообще нет планет - стоим

        Vector3 planetCenter = planetBounds.GetCenter();

        // 1. Двигаем шарик в направлении феи
        Vector3 newPosition = transform.position + moveDirection * speed * Time.deltaTime;

        // 2. Прилипаем к поверхности планеты
        Vector3 directionFromCenter = (newPosition - planetCenter).normalized;
        newPosition = planetCenter + directionFromCenter * planetBounds.walkableRadius;

        transform.position = newPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.HitTrap();
            Destroy(gameObject);
        }
        else if (other.CompareTag("Tree"))
        {
            Destroy(gameObject);
        }
    }
}