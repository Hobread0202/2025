using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{    
    [SerializeField] private float _delay;
    private float _timer;      

    
    public void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _delay)
        {
            Fire();
            _timer = 0f;
        }
    }
    private void Fire()
    {
        GameObject bullet = ObjectPoolManager.Instance.GetEnemyBullet(false);
        bullet.transform.position = gameObject.transform.position;
        bullet.transform.rotation = Quaternion.identity;
        bullet.SetActive(true);
    }
}
