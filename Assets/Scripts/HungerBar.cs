using UnityEngine;

public class HungerBar : MonoBehaviour
{
    public float maxHunger = 100f;
    public float hunger = 100f;

    public float slowestSpeed = 1.5f;
    public float fastestSpeed = 4f;

    public float GetWalkSpeed()
    {
        float percent = hunger / maxHunger;
        return Mathf.Lerp(slowestSpeed, fastestSpeed, percent);
    }
}
