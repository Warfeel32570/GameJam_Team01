using System;
using System.Collections.Generic;
using UnityEngine;

public class Bag : MonoBehaviour
{
    [Header("Slots")]
    [Tooltip("How many snacks fit in the bag")]
    [SerializeField] private int _size = 6;

    private List<Food> _foods = new List<Food>();

    public event Action OnChanged;

    public List<Food> Foods => _foods;

    public bool TryAdd(Food food)
    {
        if (_foods.Count >= _size) return false;

        _foods.Add(food);
        Debug.Log("[Bag] " + food.FoodName + " added, " + _foods.Count + "/" + _size);

        OnChanged?.Invoke();
        return true;
    }
}
