using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Vector2 _position;

    private void Update()
    {
        //위로 이동
        transform.Translate(Vector2.up * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //태그 만나면
        if (collision.CompareTag("Wall") || collision.CompareTag("Enemy"))
        {
            //싱글톤 오브젝트매니저 반환함수 호출
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }
    }
}
