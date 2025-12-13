using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class AirplaneController : MonoBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] public float moveSpeed = 20f;
    [SerializeField] public float lateralSpeed = 15f;
    [SerializeField] public float maxForwardSpeed = 80f;
    [SerializeField] public float maxLateralSpeed = 50f;

    public float boundaryX = 40f;
    public float boundaryY = 40f;

    private CharacterController cc;
    private Vector3 moveDirection;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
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