using System;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("Prompt")]
    [Tooltip("The E sign above the object, shown when the hero is close")]
    [SerializeField] private GameObject _prompt;

    public event Action OnInteracted;

    private void Start()
    {
        ShowPrompt(false);
    }

    public void ShowPrompt(bool isShown)
    {
        _prompt.SetActive(isShown);
    }

    public void Interact()
    {
        Debug.Log("[Interactable] " + name);
        OnInteracted?.Invoke();
    }
}
