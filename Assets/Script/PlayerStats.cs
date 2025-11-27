using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    public int _hp { get; private set; } = 100;
    public int _maxHp { get; private set; } = 100;
    public int _level { get; private set; } = 1;
    public int _exp { get; private set; } = 0;
    public int _maxExp { get; private set; } = 100;

    public event Action<int, int> OnHpChange;
    public event Action<int, int> OnExpChange;
    

    public void TakeDamage(int amount)
    {
        _hp -= amount;
        OnHpChange?.Invoke(_hp, _maxHp);        

        if (0 >= _hp)
        {
            
            GameManager.instance.GameOver();
        }
    }
    public void Heal(int amount)
    {
        _hp += amount;
        OnHpChange?.Invoke(_hp, _maxHp);
    }

    public void AddExp(int amount)
    {
        _exp += amount;
        OnExpChange?.Invoke(_exp, _maxExp);
        if (_exp >= _maxExp)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        _level++;
        _hp = 100;
        _exp = 0;
        _maxExp += 100;

        OnExpChange?.Invoke(_exp, _maxExp);
    }
}
