using UnityEngine;

public class PassZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Ring ring = GetComponentInParent<Ring>();
            ring.MarkPassed();
        }
    }
}