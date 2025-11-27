using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    [SerializeField] private float _spawnTime = 2.0f; //스폰주기

    private float _timer;   //타이머
    private Collider2D _spawnArea;  //스폰범위 콜라이더

    private void Awake()
    {
        _spawnArea = GetComponent<Collider2D>();
    }
    private void OnEnable()
    {
        GameManager.instance.OnTimeEvent += MinusTime;
    }

    private void Update()
    {        
        _timer += Time.deltaTime;
        if (_timer >= _spawnTime)
        {
            SpawnMeteor();
            _timer = 0f;
        }
    }
    private void OnDisable()
    {
        GameManager.instance.OnTimeEvent -= MinusTime;
    }
    
    private void SpawnMeteor()  //랜덤 생성 함수
    {
        Vector2 randomPos = new Vector2
        (
            Random.Range(_spawnArea.bounds.min.x, _spawnArea.bounds.max.x), // X는 랜덤
            _spawnArea.bounds.max.y // 위에서 아래로 향하게 하기위해 Y는 항상 위쪽
        );

        //풀에서 오브젝트 가져오기
        GameObject meteor = ObjectPoolManager.Instance.GetMeteor();
        meteor.transform.position = randomPos;
        meteor.transform.rotation = Quaternion.identity;
        
    }

    private void MinusTime()
    {
        _spawnTime -= 0.1f;
        Debug.Log("스폰단축"+_spawnTime);
    }
}
