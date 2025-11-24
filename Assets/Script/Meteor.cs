using Unity.VisualScripting;
using UnityEngine;

public class Meteor : MonoBehaviour
{
    [SerializeField] private float _speed;    
    private float _dropProbability = 0.05f;  //드랍확률 10프로   
    
    private void Update()
    {       
        //아래방향으로 이동
        transform.Translate(Vector2.down * _speed * Time.deltaTime);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //Wall 태그 만나면
        if (collision.CompareTag("Wall"))
        {
            //싱글톤 오브젝트매니저 반환함수 호출
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            DropItem();
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerStats>().TakeDamage(10);
            ObjectPoolManager.Instance.ReturnToPool(gameObject);
        }
    }

    private void DropItem()
    {
        if (Random.value <= _dropProbability) //Random.value = 0.0 ~ 1.0 사이 임의의수
        {
            GameObject item = ObjectPoolManager.Instance.GetItem();
            item.transform.position = gameObject.transform.position;
            item.transform.rotation = Quaternion.identity;
        }
    }
}
