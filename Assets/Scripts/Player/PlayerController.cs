using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("プレイヤーの入力を読み取るクラス")]
    [SerializeField] private PlayerInputReader _playerInputReader;
    [Header("プレイヤーの移動を制御するクラス")]
    [SerializeField] private PlayerMover _playerMover;

    private void Awake()
    {
        // nullチェックを行い、_playerInputReaderがnullの場合はPlayerInputReaderコンポーネントを取得する
        if (_playerInputReader == null)
            _playerInputReader = GetComponent<PlayerInputReader>();
        // nullチェックを行い、_playerMoverがnullの場合はPlayerMoverコンポーネントを取得する
        if (_playerMover == null)
            _playerMover = GetComponent<PlayerMover>();
    }

    private void Update()
    {
        // nullチェックを行う
        if (_playerMover == null)
            return;

        // nullチェックを行う
        if (_playerInputReader == null)
            return;

        // プレイヤーの移動処理を呼び出す
        _playerMover.Move(_playerInputReader.MoveInput, _playerInputReader.IsDashing);
    }

    private void OnEnable()
    {
        // nullチェックを行い、_playerInputReaderがnullの場合は処理を抜ける
        if (_playerInputReader == null)
            return;

        _playerInputReader.OnJumpPressed += HandleJump;
        _playerInputReader.OnAttackPressed += HandleAttack;
        _playerInputReader.OnDodgePressed += HandleDodge;
        _playerInputReader.OnDefenseMagicPressed += HandleDefenseMagic;
        _playerInputReader.OnUltimatePressed += HandleUltimate;
    }

    private void OnDisable()
    {
        // nullチェックを行い、_playerInputReaderがnullの場合は処理を抜ける
        if (_playerInputReader == null)
            return;

        _playerInputReader.OnJumpPressed -= HandleJump;
        _playerInputReader.OnAttackPressed -= HandleAttack;
        _playerInputReader.OnDodgePressed -= HandleDodge;
        _playerInputReader.OnDefenseMagicPressed -= HandleDefenseMagic;
        _playerInputReader.OnUltimatePressed -= HandleUltimate;
    }

    private void HandleJump()
    {
        // nullチェックを行い、_playerMoverがnullの場合は警告を出力して処理を抜ける
        if (_playerMover == null)
        {
            Debug.LogWarning("プレイヤーの移動を制御するクラスが割り当てられていません");
            return;
        }

        _playerMover.TryJump();
    }

    private void HandleAttack()
    {
        // 攻撃処理をここに追加
    }

    private void HandleDodge()
    {
        // 回避処理をここに追加
    }

    private void HandleDefenseMagic()
    {
        // 防御魔法処理をここに追加
    }

    private void HandleUltimate()
    {
        // アルティメット処理をここに追加
    }
}
