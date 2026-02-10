using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Plane Prefabs")]
    public GameObject[] planePrefabs;

    [Header("Spawn Settings")]
    public Vector3 spawnPosition = Vector3.zero;
    public Vector3 spawnRotation = Vector3.zero;

    public static GameObject PlayerInstance { get; private set; }
    public static AirplaneController PlayerController { get; private set; }

    void Awake()
    {
        SpawnPlayer();
    }

    void SpawnPlayer()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedPlane", 0);
        selectedIndex = Mathf.Clamp(selectedIndex, 0, planePrefabs.Length - 1);

        GameObject prefab = planePrefabs[selectedIndex];

        // Проверяем что префаб активен
        if (!prefab.activeSelf)
        {
            Debug.LogWarning("Префаб был неактивен! Включаем: " + prefab.name);
        }

        PlayerInstance = Instantiate(prefab, spawnPosition, Quaternion.Euler(spawnRotation));
        PlayerInstance.tag = "Player";

        // Гарантированно включаем объект
        PlayerInstance.SetActive(true);

        // Настраиваем CharacterController
        CharacterController cc = PlayerInstance.GetComponent<CharacterController>();
        if (cc == null)
        {
            cc = PlayerInstance.AddComponent<CharacterController>();
        }

        // Исправляем параметры
        float height = 2f;
        float radius = 0.5f;
        cc.height = height;
        cc.radius = radius;
        cc.stepOffset = 0.3f;
        cc.center = new Vector3(0, height / 2f, 0);
        cc.enabled = true; // Гарантированно включаем

        // Получаем/добавляем контроллер самолёта
        PlayerController = PlayerInstance.GetComponent<AirplaneController>();
        if (PlayerController == null)
        {
            PlayerController = PlayerInstance.AddComponent<AirplaneController>();
        }

        // Гарантированно включаем
        PlayerController.enabled = true;

        Debug.Log("Игрок заспавнен: " + PlayerInstance.name +
                  ", CC enabled: " + cc.enabled +
                  ", Controller enabled: " + PlayerController.enabled);
    }
}