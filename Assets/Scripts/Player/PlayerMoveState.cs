using UnityEngine;

/// <summary>
/// プレイヤーの移動状態を表すクラス
/// </summary>
public class PlayerMoveState : PlayerStateBase
{
    public PlayerMoveState(StateMachine stateMachine, PlayerController playerController) : base(stateMachine, playerController)
    {
        // base(stateMachine)で親クラスのコンストラクタを呼び出し、PlayerStateMachineのインスタンスを初期化する
    }

    /// <summary>
    /// ステートに入ったときの処理
    /// </summary>
    public override void Enter()
    {
        // 移動状態に入ったときの処理をここに追加
        Debug.Log("移動状態に入った");
    }

    public override void Update()
    {
        // 回避や攻撃などの入力があった場合は、対応するステートに切り替える処理をここに追加する
        _playerController.PlayerMover.Move(_playerController.PlayerInputReader.MoveInput, _playerController.PlayerInputReader.IsDashing);
    }

    public override void Exit()
    {
        Debug.Log("移動状態から抜けた");
    }
}
