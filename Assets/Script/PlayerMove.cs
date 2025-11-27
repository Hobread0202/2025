using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public static PlayerMove instance { get; private set; }
    private float _moveSpeed = 5f;
    private Vector2 _moveInput;
    private Rigidbody2D _rigid;
    [SerializeField] private Weapon _weapon;

    private void Awake()
    {
        instance = this;
        _rigid = GetComponent<Rigidbody2D>();
    }
    public void OnMove(InputAction.CallbackContext ctx)
    {
        _moveInput = ctx.ReadValue<Vector2>();
    }
    public void OnFire(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            _weapon.Shoot(_moveInput);
        }
    }
    private void FixedUpdate()
    {
        Vector2 velocity = _rigid.linearVelocity;
        velocity.x = _moveInput.x * _moveSpeed;
        velocity.y = _moveInput.y * _moveSpeed;
        _rigid.linearVelocity = velocity;
    }
}
