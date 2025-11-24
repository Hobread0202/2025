using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private float _speed;

    private void Update()
    {
        //아래방향으로 이동
        transform.Translate(Vector2.down * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //태그 만나면
        if (collision.CompareTag("Wall"))
        {
            //싱글톤 오브젝트매니저 반환함수 호출
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerStats>().AddExp(10);
            collision.GetComponent<PlayerStats>().Heal(10);
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }
    }
}
