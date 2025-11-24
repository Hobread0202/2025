using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int _hp { get; private set; } = 100;
    public int _level { get; private set; } = 1;
    public int _exp { get; private set; } = 0;
    private int _maxExp = 100;

    public void TakeDamage(int amount)
    {
        _hp -= amount;
        Debug.Log("현재체력" + (_hp));
        if (0 >= _hp)
        {
            Destroy(gameObject);
        }
    }
    public void Heal(int amount)
    {
        _hp += amount;
        Debug.Log("현재체력" + (_hp));
    }

    public void AddExp(int amount)
    {
        _exp += amount;
        Debug.Log("경험치획득" + "현재exp" + (_exp));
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

        Debug.Log("레벨업"+ "현재exp"+ (_exp));
    }
}
