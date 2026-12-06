using UnityEngine;

public class HungerBar : MonoBehaviour
{
    public float maxHunger = 100f;
    public float hunger = 100f;
    public float drainPerSecond = 1f;

    public float slowestSpeed = 1.5f;
    public float fastestSpeed = 4f;

    DialogueBox dialogueBox;
    CutscenePlayer cutscenePlayer;

    void Start()
    {
        if (GameManager.instance != null)
            hunger = GameManager.instance.hunger;

        dialogueBox = FindFirstObjectByType<DialogueBox>();
        cutscenePlayer = FindFirstObjectByType<CutscenePlayer>();
    }

    void Update()
    {
        bool isTalking = dialogueBox != null && dialogueBox.IsActive;
        bool isWatching = cutscenePlayer != null && cutscenePlayer.IsPlaying;

        if (!isTalking && !isWatching)
            hunger = Mathf.Max(0f, hunger - drainPerSecond * Time.deltaTime);

        if (GameManager.instance != null)
            GameManager.instance.hunger = Mathf.CeilToInt(hunger);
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
