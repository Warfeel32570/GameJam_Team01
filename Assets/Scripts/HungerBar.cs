using UnityEngine;

public class HungerBar : MonoBehaviour
{
    public float maxHunger = 100f;
    public float hunger = 100f;
    public float drainPerSecond = 1f;

    public float slowestSpeed = 1.5f;
    public float fastestSpeed = 4f;

    void Update()
    {
        hunger = Mathf.Max(0f, hunger - drainPerSecond * Time.deltaTime);
    }

    public void Eat(float amount)
    {
        hunger = Mathf.Min(maxHunger, hunger + amount);
    }

    public float GetWalkSpeed()
    {
        float percent = hunger / maxHunger;
        return Mathf.Lerp(slowestSpeed, fastestSpeed, percent);
    }
}
