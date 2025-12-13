using UnityEngine;

public class AirplaneVisualTilt : MonoBehaviour
{
    [Header("Animation settings")]
    public float maxPitch = 35f;
    public float maxRoll = 35f;
    public float maxYaw = 25f;
    public float tiltSpeed = 8f;

    private void Update()
    {
        float pitchInput = Input.GetKey(KeyCode.S) ? 1f : Input.GetKey(KeyCode.W) ? -1f : 0f;

        float rollInput = Input.GetKey(KeyCode.A) ? -1f : Input.GetKey(KeyCode.D) ? 1f : 0f;

        float yawInput = 0f;
        if (Mathf.Abs(pitchInput) > 0f && Mathf.Abs(rollInput) > 0f)
        {
            yawInput = rollInput * 1f;
        }

        Vector3 targetEuler = new Vector3(
            -pitchInput * maxPitch,
            yawInput * maxYaw,
            -rollInput * maxRoll
        );

        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            Quaternion.Euler(targetEuler),
            Time.deltaTime * tiltSpeed
        );
    }
}