public abstract class PlayerStateBase : IState
{
    // protected修飾子を使用することで、派生クラスからアクセス可能にする
    protected StateMachine _stateMachine;
    protected PlayerController _playerController;

    /// <summary>
    /// PlayerStateBaseのコンストラクタ
    /// </summary>
    /// <param name="stateMachine">ステートマシンのインスタンス</param>
    /// <param name="playerController">プレイヤー制御クラスのインスタンス</param>
    public PlayerStateBase(StateMachine stateMachine, PlayerController playerController)
    {
        _stateMachine = stateMachine;
        _playerController = playerController;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}
