// AirplaneVisualTilt.cs - ОБНОВЛЁННАЯ ВЕРСИЯ С YAW (ПОТОК НАКЛОН)
using UnityEngine;

public class AirplaneVisualTilt : MonoBehaviour
{
    [Header("Настройки анимации")]
    public float maxPitch = 35f;     // наклон носа вверх/вниз (W/S)
    public float maxRoll = 35f;      // наклон крыльев лево/право (A/D)
    public float maxYaw = 25f;       // поворот по Y (только при комбо W/S + A/D)
    public float tiltSpeed = 8f;     // скорость сглаживания

    private void Update()
    {
        // Pitch (нос вверх/вниз): W=-1 (вверх), S=+1 (вниз)
        float pitchInput = Input.GetKey(KeyCode.S) ? 1f : Input.GetKey(KeyCode.W) ? -1f : 0f;

        // Roll (наклон крыльев): A=+1 (левый), D=-1 (правый)
        float rollInput = Input.GetKey(KeyCode.A) ? -1f : Input.GetKey(KeyCode.D) ? 1f : 0f;

        // Yaw (боковой поворот): ТОЛЬКО когда pitch И roll активны!
        // В сторону roll: A (левый roll) → yaw влево (-Y), D (правый) → yaw вправо (+Y)
        float yawInput = 0f;
        if (Mathf.Abs(pitchInput) > 0f && Mathf.Abs(rollInput) > 0f)
        {
            yawInput = rollInput * 1f;  // +1 для D (правый yaw), -1 для A (левый yaw)
        }

        // Целевой поворот (X=pitch, Y=yaw, Z=roll)
        Vector3 targetEuler = new Vector3(
            -pitchInput * maxPitch,     // X: нос вверх (отрицательный для W)
            yawInput * maxYaw,          // Y: боковой поворот (комбо только!)
            -rollInput * maxRoll        // Z: правый наклон (отрицательный для D)
        );

        // Плавный lerp к цели
        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            Quaternion.Euler(targetEuler),
            Time.deltaTime * tiltSpeed
        );
    }
}