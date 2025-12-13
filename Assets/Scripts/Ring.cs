using UnityEngine;

public class Ring : MonoBehaviour
{
    public float forwardIncrease = 3f;
    public float lateralIncrease = 1.5f;

    [HideInInspector] public bool hasPassed = false;

    public void MarkPassed()
    {
        hasPassed = true;
        GameManager.Instance.PassRing(this);
    }
}