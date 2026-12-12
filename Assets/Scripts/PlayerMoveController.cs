using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMoveController : MonoBehaviour
{
    private PlayerInput _playerInput;
    private Rigidbody _rigidbody;
    private Animator _animator;

    [Header("移動速度")]
    [SerializeField, Range(5f, 10f)] private float _moveSpeed = 5f;
    [Header("回転速度")]
    [SerializeField, Range(5f, 10f)] private float _rotateSpeed = 5f;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
    }

    /// <summary>
    /// InputSystemのMoveアクションが呼ばれたときに実行される
    /// </summary>
    /// <param name="context"></param>
    public void OnMove(InputAction.CallbackContext context)
    {
        _playerInput = new PlayerInput(context);
    }

    void FixedUpdate()
    {
        // 2D入力を3D空間の移動方向へ変換
        Vector3 moveDirection =
            new Vector3(_playerInput.MoveInput.x, 0f, _playerInput.MoveInput.y);

        // 斜め移動が速くなりすぎないようにする
        if (moveDirection.sqrMagnitude > 1f)
        {
            moveDirection.Normalize();
        }

        Move(moveDirection);
        Rotate(moveDirection);
    }

    /// <summary>
    /// キャラクターを移動させる
    /// </summary>
    /// <param name="direction"></param>
    private void Move(Vector3 direction)
    {
        Vector3 nextPosition =
            _rigidbody.position
            + direction * _moveSpeed * Time.fixedDeltaTime;

        _rigidbody.MovePosition(nextPosition);
    }

    // キャラクターを移動方向へ向かせる
    private void Rotate(Vector3 direction)
    {
        // 入力がなければ回転しない
        if (direction.sqrMagnitude < 0.01f)
        {
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        Quaternion newRotation =
            Quaternion.Slerp(
                _rigidbody.rotation,
                targetRotation,
                _rotateSpeed * Time.fixedDeltaTime
            );

        _rigidbody.MoveRotation(newRotation);
    }
}
