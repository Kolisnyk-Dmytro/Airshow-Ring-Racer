using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0, 8, -25);
    public float smoothSpeed = 0.1f;
    public bool autoFindPlayer = true;

    private Transform target;

    void Awake()
    {
        if (autoFindPlayer)
        {
            // Подождём спавна в Start, если в Awake ещё нет
        }
    }

    void Start()
    {
        if (autoFindPlayer)
        {
            FindPlayer();
        }
    }

    void LateUpdate()
    {
        if (target == null)
        {
            // Попробуем найти снова (на случай респавна)
            if (autoFindPlayer) FindPlayer();
            return;
        }

        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed);
        transform.LookAt(target);
    }

    void FindPlayer()
    {
        // Ищем через PlayerSpawner (предпочтительно)
        if (PlayerSpawner.PlayerInstance != null)
        {
            target = PlayerSpawner.PlayerInstance.transform;
            return;
        }

        // Fallback: ищем по тегу
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }

    // Публичный метод для ручной установки цели
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}