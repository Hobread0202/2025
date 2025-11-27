using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float _speed = 0.5f;
    private Vector3 _targetPos;
    private Vector3 _direction;


    private void OnEnable()
    {
        _targetPos = PlayerMove.instance.transform.position;
        _direction = (_targetPos - transform.position).normalized;
        GameManager.instance.OnTimeEvent += MinusTime;
    }
    private void Update()
    {
        transform.Translate(_direction  * _speed * Time.deltaTime);
    }
    private void OnDisable()
    {
        _targetPos = Vector3.zero;
        _direction = Vector3.zero;
        GameManager.instance.OnTimeEvent -= MinusTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
        {
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerStats>().TakeDamage(10);
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }
    }

    private void MinusTime()
    {
        _speed += 0.5f;
        
    }
}
