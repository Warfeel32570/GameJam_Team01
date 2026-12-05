using UnityEngine;

[CreateAssetMenu(fileName = "Food", menuName = "Food")]
public class Food : ScriptableObject
{
    [Header("Info")]
    [Tooltip("Name shown in the inventory")]
    [SerializeField] private string _foodName;
    [Tooltip("Picture in the inventory slot")]
    [SerializeField] private Sprite _icon;
    [Tooltip("Sprite of the food lying in the world")]
    [SerializeField] private Sprite _worldSprite;

    [Header("Hunger")]
    [Tooltip("How much hunger this food fills when eaten")]
    [SerializeField] private float _fillValue = 20f;

    public string FoodName => _foodName;
    public Sprite Icon => _icon;
    public Sprite WorldSprite => _worldSprite;
    public float FillValue => _fillValue;
}
