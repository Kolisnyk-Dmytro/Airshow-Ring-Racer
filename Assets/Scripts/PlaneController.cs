using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class AirplaneController : MonoBehaviour
{
    [Header("Move settings")]
    [SerializeField] public float moveSpeed = 20f;
    [SerializeField] public float lateralSpeed = 15f;
    [SerializeField] public float maxForwardSpeed = 80f;
    [SerializeField] public float maxLateralSpeed = 50f;

    public float boundaryX = 40f;
    public float boundaryY = 40f;

    private CharacterController cc;
    private Vector3 moveDirection;
    private bool controllerReady = false;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        ValidateController();
    }

    void OnEnable()
    {
        ValidateController();
    }

    void ValidateController()
    {
        if (cc == null)
        {
            cc = GetComponent<CharacterController>();
        }

        if (cc != null && !cc.enabled)
        {
            Debug.LogWarning("CharacterController был отключён, включаем: " + gameObject.name, this);
            cc.enabled = true;
        }

        controllerReady = (cc != null && cc.enabled);
    }

    void Update()
    {
        // Проверка каждый кадр
        if (cc == null)
        {
            Debug.LogError("CharacterController отсутствует!", this);
            return;
        }

        if (!cc.enabled)
        {
            Debug.LogWarning("CharacterController отключён, пробуем включить", this);
            cc.enabled = true;
            return;
        }

        if (!gameObject.activeInHierarchy)
        {
            return;
        }

        // Основная логика движения
        Vector3 right = Camera.main.transform.right;
        Vector3 up = Camera.main.transform.up;
        right.Normalize();
        up.Normalize();

        moveDirection = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) moveDirection -= up;
        if (Input.GetKey(KeyCode.S)) moveDirection += up;
        if (Input.GetKey(KeyCode.A)) moveDirection -= right;
        if (Input.GetKey(KeyCode.D)) moveDirection += right;

        moveDirection = moveDirection.normalized * lateralSpeed;

        Vector3 forwardMovement = transform.forward * moveSpeed;
        cc.Move((forwardMovement + moveDirection) * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -boundaryX, boundaryX);
        pos.y = Mathf.Clamp(pos.y, 0f, boundaryY);
        transform.position = pos;
    }

    public void AddForwardSpeed(float amount)
    {
        moveSpeed = Mathf.Min(moveSpeed + amount, maxForwardSpeed);
    }

    public void AddLateralSpeed(float amount)
    {
        lateralSpeed = Mathf.Min(lateralSpeed + amount, maxLateralSpeed);
    }
}