using UnityEngine;
using UnityEngine.UI;

public class PlayerHpUI : MonoBehaviour
{
    [SerializeField]private PlayerStats _player;
    [SerializeField]private Slider _hpSlider;

    private void Start()
    {        
        _hpSlider.maxValue = _player._maxHp;
        _hpSlider.value = _player._hp;

        //플레이어 구독
        _player.OnHpChange += UpdateHPBar;
    }

    private void UpdateHPBar(int currentHP, int maxHP)
    {
        _hpSlider.maxValue = maxHP;
        _hpSlider.value = currentHP;
    }

    private void OnDestroy()
    {
        //구독해제
        if (_player != null)
            _player.OnHpChange -= UpdateHPBar;
    }

}
