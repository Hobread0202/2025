using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    //사용할 프리팹
    [SerializeField] private GameObject[] _enemy;
    [SerializeField] private GameObject[] _meteor;
    [SerializeField] private GameObject[] _bullet;
    [SerializeField] private GameObject[] _enemyBullet;
    [SerializeField] private GameObject[] _item;


    [SerializeField] private int _amount;

    //활용할 프리팹들 넣을 큐
    private Queue<GameObject> _enemyPool = new Queue<GameObject>();
    private Queue<GameObject> _meteorPool = new Queue<GameObject>();
    private Queue<GameObject> _bulletPool = new Queue<GameObject>();
    private Queue<GameObject> _enemyBulletPool = new Queue<GameObject>();
    private Queue<GameObject> _itemPool = new Queue<GameObject>();

    private void Awake()
    {
        //오브젝트풀매니저가 없다면
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); //있다면 파괴
            return;
        }

        //프리팹들 수납공간
        Init(_enemy, _enemyPool);
        Init(_meteor, _meteorPool);
        Init(_bullet, _bulletPool);
        Init(_enemyBullet, _enemyBulletPool);
        Init(_item, _itemPool);
    }

    //초기화 함수
    private void Init(GameObject[] prefabs, Queue<GameObject> pool)
    {
        //amount 만큼 복사
        for (int i = 0; i < _amount; i++)
        {
            GameObject prefab = Instantiate(prefabs[0]); //첫번째부터
            prefab.SetActive(false); //기본값 비활성화
            pool.Enqueue(prefab);            
        }
    }

    //불러오기 함수
    public GameObject GetBullet()
    {
        //큐안에 총알있으면
        if (_bulletPool.Count > 0)
        {
            //처음들어온것부터 꺼내서 활성화
            GameObject bullet = _bulletPool.Dequeue();
            bullet.SetActive(true);
            return bullet;
        }

        //amount보다 사용량많아서 없으면 새로만들기
        GameObject newbullet = Instantiate(_bullet[0]);
        return newbullet;
    }

    public GameObject GetEnemyBullet(bool isSetActive = true)
    {
        if (_enemyBulletPool.Count > 0)
        {
            GameObject enemyBullet = _enemyBulletPool.Dequeue();
            enemyBullet.SetActive(isSetActive);
            return enemyBullet;
        }
        GameObject newEnemyBullet = Instantiate(_enemyBullet[0]);
        return newEnemyBullet;
    }

    public GameObject GetEnemy()
    {
        if (_enemyPool.Count > 0)
        {
            GameObject enemy = _enemyPool.Dequeue();
            enemy.SetActive(true);
            return enemy;
        }
        GameObject newEnemy = Instantiate(_enemy[0]);
        return newEnemy;
    }

    public GameObject GetItem()
    {
        if (_itemPool.Count > 0)
        {
            GameObject item = _itemPool.Dequeue();
            item.SetActive(true);
            return item;
        }
        GameObject newitem = Instantiate(_item[0]);
        return newitem;
    }

    public GameObject GetMeteor()
    {
        if (_meteorPool.Count > 0)
        {
            GameObject meteor = _meteorPool.Dequeue();
            meteor.SetActive(true);
            return meteor;
        }
        GameObject newmeteor = Instantiate(_meteor[0]);
        return newmeteor;
    }

    //반환하기 함수
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);

        //어떤 풀에 넣을지
        if (obj.CompareTag("Bullet"))
        {
            _bulletPool.Enqueue(obj);
        }
        if (obj.CompareTag("Enemy"))
        {
            _enemyPool.Enqueue(obj);
        }
        if (obj.CompareTag("Item"))
        {
            _itemPool.Enqueue(obj);
        }
        if (obj.CompareTag("Meteor"))
        {
            _meteorPool.Enqueue(obj);
        }
        if (obj.CompareTag("EnemyBullet"))
        {
            _enemyBulletPool.Enqueue(obj);
        }
    }
}
