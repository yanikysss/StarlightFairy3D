using UnityEngine;

public class WitchAI : MonoBehaviour
{
    // Состояния ведьмы
    public enum WitchState { Patrol, Alert, Chase, Retreat }

    [Header("Ссылки")]
    public Transform fairy;
    public PlanetBounds planetBounds;

    [Header("Настройки FSM")]
    public float detectRadius = 6f;      // Радиус, в котором ведьма замечает фею
    public float forgetRadius = 12f;     // Если фея убежала дальше этого радиуса - ведьма отступает
    public float patrolSpeed = 2f;       // Скорость патрулирования
    public float chaseSpeed = 6f;        // Скорость погони (чуть медленнее феи)
    public float reactionTime = 0.5f;    // Время "замирания" в состоянии Alert
    public float retreatTime = 2f;       // Сколько времени ведьма отступает

    [Header("Стрельба")]
    public GameObject spellPrefab;       // Ссылка на префаб заклинания
    public float shootCooldown = 2f;     // Как часто стреляет (в секундах)
    private float shootTimer;

    private WitchState currentState = WitchState.Patrol;
    private float stateTimer = 0f;
    private Vector3 patrolTarget;

    void Start()
    {
        SetState(WitchState.Patrol);
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver || fairy == null || planetBounds == null) return;

        stateTimer += Time.deltaTime;
        float distanceToFairy = Vector3.Distance(transform.position, fairy.position);

        // Логика переключения состояний
        switch (currentState)
        {
            case WitchState.Patrol:
                DoPatrol();
                // Если фея близко - переходим в тревогу
                if (distanceToFairy < detectRadius) SetState(WitchState.Alert);
                break;

            case WitchState.Alert:
                DoAlert();
                // Если фея убежала - возвращаемся в патруль
                if (distanceToFairy > detectRadius) SetState(WitchState.Patrol);
                // Если прошло время реакции - начинаем погоню
                else if (stateTimer > reactionTime) SetState(WitchState.Chase);
                break;

            case WitchState.Chase:
                DoChase();
                // Если догнали фею (ближе 0.6 метра) - игра окончена
                if (distanceToFairy < 0.6f) GameManager.Instance.CaughtByWitch();
                // Если фея убежала слишком далеко - отступаем
                if (distanceToFairy > forgetRadius) SetState(WitchState.Retreat);

                // Логика стрельбы
                shootTimer += Time.deltaTime;
                if (shootTimer >= shootCooldown)
                {
                    ShootSpell();
                    shootTimer = 0f;
                }
                break;

            case WitchState.Retreat:
                DoRetreat();
                // Если время отступления вышло - возвращаемся в патруль
                if (stateTimer > retreatTime) SetState(WitchState.Patrol);
                break;
        }
    }

    // Метод для смены состояния (сбрасывает таймер и меняет цвет)
    private void SetState(WitchState newState)
    {
        currentState = newState;
        stateTimer = 0f;

        // Визуальный эффект
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            if (newState == WitchState.Chase)
                rend.material.color = Color.red; // В погоне - красная
            else if (newState == WitchState.Alert)
                rend.material.color = Color.yellow; // Заметила - желтая
            else
                rend.material.color = new Color(0.6f, 0.2f, 0.8f); // В патруле - фиолетовая
        }

        if (newState == WitchState.Patrol)
        {
            PickNewPatrolPoint();
        }
    }

    // --- ЛОГИКА СОСТОЯНИЙ ---

    private void DoPatrol()
    {
        Vector3 dirToTarget = (patrolTarget - transform.position).normalized;
        MoveOnSphere(dirToTarget, patrolSpeed);

        // Если долетели до точки - выбираем новую
        if (Vector3.Distance(transform.position, patrolTarget) < 0.5f)
        {
            PickNewPatrolPoint();
        }
    }

    private void DoAlert()
    {
        // Стоим на месте, поворачиваемся к фее
        Vector3 lookDir = (fairy.position - transform.position).normalized;
        transform.up = lookDir;
    }

    private void DoChase()
    {
        Vector3 dirToFairy = (fairy.position - transform.position).normalized;
        MoveOnSphere(dirToFairy, chaseSpeed);
    }

    private void DoRetreat()
    {
        // Летим в противоположную от феи сторону
        Vector3 retreatDir = (transform.position - fairy.position).normalized;
        MoveOnSphere(retreatDir, patrolSpeed);
    }

    // --- СТРЕЛЬБА ---

    private void ShootSpell()
    {
        if (spellPrefab != null && fairy != null)
        {
            // Направление от ведьмы к фее
            Vector3 directionToFairy = (fairy.position - transform.position).normalized;

            // Создаем заклинание чуть впереди ведьмы, чтобы оно не спавнилось внутри нее
            Vector3 spawnPos = transform.position + directionToFairy * 1f;

            // Создаем шарик
            GameObject spell = Instantiate(spellPrefab, spawnPos, Quaternion.identity);

            // Настраиваем его направление
            SpellProjectile spellScript = spell.GetComponent<SpellProjectile>();
            if (spellScript != null)
            {
                spellScript.Setup(directionToFairy);
            }
        }
    }

    // --- ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ---

    private void MoveOnSphere(Vector3 direction, float speed)
    {
        Vector3 planetCenter = planetBounds.GetCenter();
        Vector3 newPosition = transform.position + direction * speed * Time.deltaTime;

        // Прилипаем к поверхности сферы
        Vector3 directionFromCenter = (newPosition - planetCenter).normalized;
        newPosition = planetCenter + directionFromCenter * planetBounds.walkableRadius;

        // Проверка деревьев (чтобы ведьма не проходила сквозь них)
        float checkDistance = 1.2f;
        if (direction != Vector3.zero)
        {
            Ray ray = new Ray(transform.position, direction);
            if (Physics.Raycast(ray, out RaycastHit hit, checkDistance))
            {
                if (hit.collider.CompareTag("Tree")) newPosition = transform.position;
            }
        }

        transform.position = newPosition;
        transform.up = directionFromCenter;
    }

    private void PickNewPatrolPoint()
    {
        Vector3 planetCenter = planetBounds.GetCenter();
        Vector2 randomCircle = Random.insideUnitCircle.normalized;
        Vector3 randomDirection = new Vector3(randomCircle.x, randomCircle.y, Random.Range(-0.5f, 0.5f)).normalized;
        patrolTarget = planetCenter + randomDirection * planetBounds.walkableRadius;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Если ведьма в погоне и коснулась феи - проигрыш
        if (other.CompareTag("Player") && currentState == WitchState.Chase)
        {
            GameManager.Instance.CaughtByWitch();
        }
    }
}