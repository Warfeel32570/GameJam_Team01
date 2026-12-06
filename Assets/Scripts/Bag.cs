using System;
using System.Collections.Generic;
using UnityEngine;

public class Bag : MonoBehaviour
{
    [Header("Slots")]
    [Tooltip("How many snacks fit in the bag")]
    [SerializeField] private int _size = 6;

    private List<Food> _foods = new List<Food>();
    private HungerBar _hunger;

    public event Action OnChanged;
    public event Action OnFull;
    public event Action<Food, int> OnEaten;
    public event Action OnNotHungry;

    public List<Food> Foods => _foods;

    private void Awake()
    {
        _hunger = GetComponent<HungerBar>();
    }

    public bool TryAdd(Food food)
    {
        if (_foods.Count >= _size)
        {
            SoundManager.PlayBagFull();
            OnFull?.Invoke();
            return false;
        }

        _foods.Add(food);
        SoundManager.PlayPickup();
        Debug.Log("[Bag] " + food.FoodName + " added, " + _foods.Count + "/" + _size);

        OnChanged?.Invoke();
        return true;
    }

    private void Update()
    {
        for (var i = 0; i < _size; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) Eat(i);
        }
    }

    public void Eat(int index)
    {
        if (index >= _foods.Count) return;
        if (_hunger.hunger >= _hunger.maxHunger)
        {
            SoundManager.PlayBagFull();
            OnNotHungry?.Invoke();
            return;
        }

        var food = _foods[index];
        _foods.RemoveAt(index);
        _hunger.Eat(food.FillValue);
        SoundManager.PlayEat();
        Debug.Log("[Bag] ate " + food.FoodName + ", fills " + food.FillValue);

        OnEaten?.Invoke(food, index);
        OnChanged?.Invoke();
    }
}
