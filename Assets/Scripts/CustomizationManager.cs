using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CustomizationManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown planeDropdown;
    public RawImage previewImage;

    [Header("Самолёты")]
    public GameObject[] planePrefabs;        // перетащи префабы самолётов сюда
    public RenderTexture previewRenderTexture; // создадим ниже

    private GameObject currentPreviewModel;

    void Start()
    {
        // Настраиваем дропдаун
        planeDropdown.ClearOptions();

        List<string> options = new List<string>();
        for (int i = 0; i < planePrefabs.Length; i++)
        {
            options.Add(planePrefabs[i].name); // имя префаба = название самолёта
        }

        planeDropdown.AddOptions(options);

        // Загружаем сохранённый выбор (если есть)
        int savedIndex = PlayerPrefs.GetInt("SelectedPlane", 0);
        planeDropdown.value = savedIndex;
        planeDropdown.onValueChanged.AddListener(OnPlaneSelected);

        // Показываем первый самолёт
        OnPlaneSelected(savedIndex);

        // Создаём Render Texture, если ещё нет
        if (previewRenderTexture == null)
        {
            previewRenderTexture = new RenderTexture(512, 512, 24);
            previewImage.texture = previewRenderTexture;
        }
    }

    public void OnPlaneSelected(int index)
    {
        if (currentPreviewModel != null)
            Destroy(currentPreviewModel);

        GameObject prefab = planePrefabs[index];

        // ВАЖНО: Создаём копию, не меняем оригинал
        currentPreviewModel = Instantiate(prefab, Vector3.zero, Quaternion.identity);

        // Отключаем контроллер на КОПИИ, не на префабе
        var controller = currentPreviewModel.GetComponent<AirplaneController>();
        if (controller) controller.enabled = false;

        // Отключаем CharacterController тоже
        var cc = currentPreviewModel.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        // Создаём временную камеру для рендера превью
        GameObject previewCamObj = new GameObject("PreviewCam");
        Camera previewCam = previewCamObj.AddComponent<Camera>();
        previewCam.targetTexture = previewRenderTexture;
        previewCam.clearFlags = CameraClearFlags.SolidColor;
        previewCam.backgroundColor = new Color(0.1f, 0.1f, 0.1f);
        previewCam.cullingMask = 1 << LayerMask.NameToLayer("Default"); // или свой слой
        previewCamObj.transform.position = new Vector3(0, 1.5f, 0);
        previewCamObj.transform.LookAt(currentPreviewModel.transform);

        // Сохраняем выбор
        PlayerPrefs.SetInt("SelectedPlane", index);
        PlayerPrefs.Save();

        // Запускаем вращение модели (опционально)
        StartCoroutine(RotatePreviewModel());
    }

    private System.Collections.IEnumerator RotatePreviewModel()
    {
        while (true)
        {
            if (currentPreviewModel != null)
            {
                currentPreviewModel.transform.Rotate(0, 30f * Time.deltaTime, 0);
            }
            yield return null;
        }
    }

    // Добавь в CustomizationManager
    public void BackToMenu()
    {
        // Очищаем превью перед выходом
        if (currentPreviewModel != null)
        {
            Destroy(currentPreviewModel);
        }
        SceneManager.LoadScene(0);
    }
}