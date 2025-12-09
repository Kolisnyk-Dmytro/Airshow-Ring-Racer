// AirplaneController.cs
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class AirplaneController : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 20f;
    public float lateralSpeed = 15f;        // скорость влево/вправо и вверх/вниз
    public float boundaryX = 40f;            // половина ширины коридора
    public float boundaryY = 20f;            // половина высоты коридора

    private CharacterController cc;
    private Vector3 moveDirection;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        // WASD относительно камеры
        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;
        Vector3 up = Camera.main.transform.up;

        forward.y = 0; right.y = 0; up.y = 0; // убираем наклон камеры по Y
        forward.Normalize(); right.Normalize(); up.Normalize();

        moveDirection = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) moveDirection += up;
        if (Input.GetKey(KeyCode.S)) moveDirection -= up;
        if (Input.GetKey(KeyCode.A)) moveDirection -= right;
        if (Input.GetKey(KeyCode.D)) moveDirection += right;

        moveDirection = moveDirection.normalized * lateralSpeed;

        // Автоматическое движение вперёд
        Vector3 forwardMovement = transform.forward * moveSpeed;

        cc.Move((forwardMovement + moveDirection) * Time.deltaTime);

        // Ограничение по невидимым стенам (на всякий случай)
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -boundaryX, boundaryX);
        pos.y = Mathf.Clamp(pos.y, -boundaryY + 5f, boundaryY + 5f); // +5 чтобы не в пол
        transform.position = pos;
    }

    public void AddSpeed(float amount)
    {
        moveSpeed += amount;
    }
}