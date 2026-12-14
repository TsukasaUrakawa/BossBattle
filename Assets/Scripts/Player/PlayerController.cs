using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("プレイヤーの入力を読み取るクラス")]
    [SerializeField] private PlayerInputReader _playerInputReader;
    /// <summary>
    /// PlayerInputReaderクラスのインスタンスを外部から取得するためのプロパティ
    /// </summary>
    public PlayerInputReader PlayerInputReader => _playerInputReader;

    [Header("プレイヤーの移動を制御するクラス")]
    [SerializeField] private PlayerMover _playerMover;
    /// <summary>
    /// PlayerMoverクラスのインスタンスを外部から取得するためのプロパティ
    /// </summary>
    public PlayerMover PlayerMover => _playerMover;

    /// <summary>
    /// ステートマシンを管理するクラスのインスタンス
    /// </summary>
    private StateMachine _stateMachine;

    private void Awake()
    {
        // nullチェックを行い、_playerInputReaderがnullの場合はPlayerInputReaderコンポーネントを取得する
        if (_playerInputReader == null)
            _playerInputReader = GetComponent<PlayerInputReader>();
        // nullチェックを行い、_playerMoverがnullの場合はPlayerMoverコンポーネントを取得する
        if (_playerMover == null)
            _playerMover = GetComponent<PlayerMover>();

        // StateMachineのインスタンスを作成する
        _stateMachine = new StateMachine();

        // ステートを登録する
        _stateMachine.RegisterState(new PlayerMoveState(_stateMachine, this));
        _stateMachine.RegisterState(new PlayerDodgeState(_stateMachine, this));

        // 初期ステートを移動状態に設定する
        _stateMachine?.SwitchState(typeof(PlayerMoveState));
    }

    private void Update()
    {
        // nullチェックを行う
        if (_playerMover == null)
            return;
        if (_playerInputReader == null)
            return;

        _stateMachine?.Update(); // ステートマシンのUpdateメソッドを呼び出す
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
        // 現在のステートが移動状態でない場合は処理を抜ける
        if (_stateMachine.CurrentState is not PlayerMoveState)
        {
            Debug.LogWarning("ジャンプは移動状態でのみ可能です");
            return;
        }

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
        _stateMachine?.SwitchState(typeof(PlayerDodgeState));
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
