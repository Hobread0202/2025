using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    private IEnemyState _currentState;

    
    [SerializeField] private float _speed;
    public float speed => _speed;
    public float targetPos { get; set; }


    void OnEnable()
    {
        ChangeState(new MoveState());
        
    }

    void Update()
    {       
        _currentState?.Update();
        
    }

    public void ChangeState(IEnemyState newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState.Enter(this);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            ChangeState(new DeathState());
        }
    }
}
