using UnityEngine;

public class MovingRing : MonoBehaviour
{
    public float amplitude = 20f;
    public float speed = 8f;

    private Vector3 startPos;
    private float phase;

    void Start()
    {
        startPos = transform.position;
        phase = Random.Range(0f, Mathf.PI * 2);
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed + phase) * amplitude;
        transform.position = new Vector3(startPos.x + x, transform.position.y, transform.position.z);
    }
}