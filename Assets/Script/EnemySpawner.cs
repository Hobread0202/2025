using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private float _spawnTime = 5.0f; //스폰주기

    private float _timer;   //타이머
    private void OnEnable()
    {
        GameManager.instance.OnTimeEvent += MinusTime;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _spawnTime)
        {
            SpawnEnemy();
            _timer = 0f;
        }
    }

    private void OnDisable()
    {
        GameManager.instance.OnTimeEvent -= MinusTime;
    }

    private void SpawnEnemy()
    {        
        //풀에서 오브젝트 가져오기
        GameObject enemy = ObjectPoolManager.Instance.GetEnemy();
        enemy.transform.position = gameObject.transform.position;
        enemy.transform.rotation = Quaternion.identity;

    }

    private void MinusTime()
    {
        _spawnTime -= 0.1f;
        Debug.Log("스폰단축" + _spawnTime);
    }
}
