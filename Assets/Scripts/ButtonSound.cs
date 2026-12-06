using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(SoundManager.PlayButton);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SoundManager.PlayHover();
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (eventData is PointerEventData) return;

        SoundManager.PlayHover();
    }
}
