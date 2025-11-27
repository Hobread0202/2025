using UnityEngine;

public class DeathState : IEnemyState
{
    private EnemyMove _enemy;
    public void Enter(EnemyMove enemy)
    {
        _enemy = enemy;

        ObjectPoolManager.Instance.ReturnToPool(enemy.gameObject);
    }


    public void Update()
    {
        
    }
    public void Exit()
    {
       
    }
}
