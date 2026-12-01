using UnityEngine;
using UnityEngine.InputSystem;

public class GyroInput : MonoBehaviour
{
    private UnityEngine.InputSystem.Gyroscope gyro;
    private bool gyroEnabled = false;

    public float GyroYaw { get; private set; } = 0f;
    [SerializeField] private float sensitivity = 1f;

    void Start()
    {
        if (UnityEngine.InputSystem.Gyroscope.current != null)
        {
            InputSystem.EnableDevice(UnityEngine.InputSystem.Gyroscope.current);
            gyro = UnityEngine.InputSystem.Gyroscope.current;
            gyroEnabled = true;
        }
    }

    void Update()
    {
        if (!gyroEnabled || gyro == null) return;
        Vector3 angularVelocity = gyro.angularVelocity.ReadValue();
        GyroYaw += angularVelocity.y * sensitivity * Time.deltaTime;
        GyroYaw = Mathf.Clamp(GyroYaw, -45f, 45f);
    }

    void OnDestroy()
    {
        if (gyroEnabled && UnityEngine.InputSystem.Gyroscope.current != null)
        {
            InputSystem.DisableDevice(UnityEngine.InputSystem.Gyroscope.current);
        }
    }
}