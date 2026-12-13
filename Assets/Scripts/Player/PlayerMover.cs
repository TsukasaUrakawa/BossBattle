using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    [Header("移動速度")]
    [SerializeField] private float _moveSpeed = 5f;
    [Header("ダッシュ速度")]
    [SerializeField] private float _dashSpeed = 8f;
    [Header("回転速度")]
    [SerializeField] private float _rotationSpeed = 12f;
    [Header("ジャンプの高さ")]
    [SerializeField] private float _jumpHeight = 1.5f;
    [Header("重力")]
    [SerializeField] private float _gravity = 20f;
    [Header("地面判定用のTransform")]
    [SerializeField] private Transform _groundCheckTransform;
    [Header("地面判定用のレイヤー")]
    [SerializeField] private LayerMask _groundLayer;
    [Header("地面判定用の半径")]
    [SerializeField] private float _groundCheckRadius = 0.25f;
    [Header("メインカメラ")]
    [SerializeField] private Camera _mainCamera;
    /// <summary>
    /// 地面に接地しているかどうかを示すフラグ
    /// </summary>
    public bool IsGrounded { get; private set; }
    /// <summary>
    /// 垂直方向の速度を保持する変数
    /// </summary>
    private float _verticalVelocity;
    /// <summary>
    /// 1フレームあたりの最大時間ステップを設定するための変数
    /// </summary>
    private float _maxTimeStep = 0.05f;
    /// <summary>
    /// カメラのTransformをキャッシュするための変数
    /// </summary>
    private Transform _cameraTransform;
    /// <summary>
    /// CharacterControllerコンポーネントをキャッシュするための変数
    /// </summary>
    private CharacterController _characterController;
    /// <summary>
    /// 地面に接地しているときの垂直方向の速度を固定するための変数
    /// </summary>
    private float _groundedVerticalVelocity = -2f;
    private float _rotationBorder = 0.0001f; // 回転処理を行うかどうかの境界値

    private void Awake()
    {
        // nullチェックを行い、_mainCameraがnullの場合はCamera.mainを取得する
        if (_mainCamera == null)
            _mainCamera = Camera.main;

        // MainCameraタグのカメラが無い、もしくはCamera.mainがnullの場合は警告を出力
        if (_mainCamera != null)
            _cameraTransform = _mainCamera.transform;   // メインカメラのTransformをキャッシュ
        else
            Debug.LogWarning("メインカメラが割り当てられていないか、シーン内にMainCameraというタグが付いたカメラが見つかりません");

        // nullチェックを行い、_groundTransformがnullの場合は警告を出力
        if (_groundCheckTransform == null)
            Debug.LogWarning("地面判定用のTransformが割り当てられていません");

        _characterController = GetComponent<CharacterController>(); // CharacterControllerコンポーネントをキャッシュ
    }

    /// <summary>
    /// 地面判定を更新する
    /// </summary>
    public void UpdateGroundCheck()
    {
        // nullチェックを行い、_groundCheckTransformがnullの場合は処理を抜ける
        if (_groundCheckTransform == null)
            return;

        // 上方向の速度が正の値の場合、ジャンプ中とみなし、地面判定を行わずに処理を終了
        if (_verticalVelocity > 0f)
        {
            IsGrounded = false;
            return;
        }

        // 地面判定用のSphereを使用して、地面に接地しているかどうかを判定(Triggerは無視)
        if (Physics.CheckSphere(_groundCheckTransform.position, _groundCheckRadius, _groundLayer, QueryTriggerInteraction.Ignore))
            IsGrounded = true;
        else
            IsGrounded = false;
    }

    /// <summary>
    /// ジャンプを試みる
    /// </summary>
    public void TryJump()
    {
        if (IsGrounded)
        {
            IsGrounded = false; // 接地状態を解除
            float initialVelocity = Mathf.Sqrt(2  * _gravity * _jumpHeight);    // 初速度：v0 = √(2 * g * h)
            _verticalVelocity = initialVelocity;                                // 上方向の速度を設定
        }
    }

    public void Move(Vector2 input, bool isDashing)
    {
        // nullチェックを行い、_cameraTransformがnullの場合は処理を抜ける
        if (_cameraTransform == null)
            return;

        UpdateGroundCheck(); // 地面判定を更新

        // 接地している場合、垂直方向の速度が負の値であれば、地面に接地しているとみなす
        if (IsGrounded && _verticalVelocity < 0f)
            _verticalVelocity = _groundedVerticalVelocity;

        float deltaTime = Mathf.Min(Time.deltaTime, _maxTimeStep);  // フレーム時間を最大時間ステップで制限
        _verticalVelocity -= _gravity * deltaTime;                  // 重力を適用して垂直方向の速度を更新

        Vector3 forward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized; // カメラ正面のy成分を除いた方向を取得
        Vector3 right = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;     // カメラ右方向のy成分を除いた方向を取得

        Vector3 moveDirection = (forward * input.y + right * input.x);  // 入力に基づいて移動方向を計算
        Vector3 direction = Vector3.ClampMagnitude(moveDirection, 1f);  // 移動方向を正規化して最大長さを1に制限
        _characterController.Move(direction * (isDashing ? _dashSpeed : _moveSpeed) * deltaTime + Vector3.up * _verticalVelocity * deltaTime); // CharacterControllerを使用して移動
        
        if (direction.sqrMagnitude > _rotationBorder) // 移動方向がほぼゼロでない場合に回転処理を行う
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);                                         // 移動方向に向かせる回転を計算
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * deltaTime);  // 回転をスムーズに補間
        }
    }
}
