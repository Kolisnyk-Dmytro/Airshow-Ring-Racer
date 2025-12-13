using UnityEngine;

public class MissZone : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Ring ring = GetComponentInParent<Ring>();
            if (!ring.hasPassed)
            {
                Debug.LogError("💀 MISSED RING!");
                GameManager.Instance.GameOver();
            }
        }
    }
}