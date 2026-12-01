using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Фея
    public float distance = 8f;
    public float height = 4f;
    public float smoothSpeed = 5f;

    [Header("Gyro Settings")]
    public GyroInput gyroInput; // Перетащим сюда камеру (или объект с GyroInput)
    public float gyroMultiplier = 0.5f; // Насколько сильно гироскоп влияет на камеру

    void LateUpdate()
    {
        if (target == null) return;

        PlanetBounds bounds = target.GetComponent<FairyController3D>().planetBounds;
        if (bounds == null) return;

        Vector3 planetCenter = bounds.GetCenter();
        Vector3 upDirection = (target.position - planetCenter).normalized;

        // Направление взгляда феи (куда она бежит)
        Vector3 forwardDirection = target.forward;

        // 1. Учитываем поворот от гироскопа (если он есть)
        float gyroYaw = 0f;
        if (gyroInput != null)
        {
            gyroYaw = gyroInput.GyroYaw * gyroMultiplier;
        }

        // Поворачиваем направление "вперед" на угол от гироскопа вокруг оси "вверх" планеты
        Quaternion gyroRotation = Quaternion.AngleAxis(gyroYaw, upDirection);
        Vector3 finalForward = gyroRotation * forwardDirection;

        // 2. Вычисляем желаемую позицию камеры (сзади и сверху)
        Vector3 desiredPosition = target.position - finalForward * distance + upDirection * height;

        // 3. Плавно двигаем камеру
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // 4. Камера смотрит на фею
        Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position, upDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
    }
}