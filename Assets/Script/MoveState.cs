using UnityEngine;

public class MoveState : IEnemyState
{
    float minX = -9f;
    float maxX = 9f;
    private EnemyMove _enemy;
    public void Enter(EnemyMove enemy)
    {
        _enemy = enemy;
        _enemy.targetPos = Random.Range(minX, maxX);
    }

    public void Update()
    {
        Vector2 pos = _enemy.transform.position;
        Vector2 targetPos = new Vector2(_enemy.targetPos, pos.y);

        _enemy.transform.position = Vector2.MoveTowards(pos, targetPos, _enemy.speed * Time.deltaTime);

        if (pos == targetPos)
        {         
            _enemy.targetPos = Random.Range(minX, maxX);
        }
    }
    public void Exit()
    {
        
    }
}
