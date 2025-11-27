using UnityEngine;
using UnityEngine.UI;

public class ExpBarUI : MonoBehaviour
{
    [SerializeField] private PlayerStats _player;
    [SerializeField] private Slider _expSlider;

    private void Start()
    {
        _expSlider.maxValue = _player._maxExp;
        _expSlider.value = _player._exp;

        //플레이어 구독
        _player.OnExpChange += UpdateExpBar;
    }

    private void UpdateExpBar(int currentExp, int maxExp)
    {
        _expSlider.maxValue = maxExp;
        _expSlider.value = currentExp;
    }

    private void OnDestroy()
    {
        //구독해제
        if (_player != null)
            _player.OnExpChange -= UpdateExpBar;
    }

}
