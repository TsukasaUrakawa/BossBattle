using UnityEngine;

public class PlayerDodgeState : PlayerStateBase
{
    public PlayerDodgeState(StateMachine stateMachine, PlayerController playerController) : base(stateMachine, playerController)
    {
        // base(stateMachine)で親クラスのコンストラクタを呼び出し、PlayerStateMachineのインスタンスを初期化する
    }

    public override void Enter()
    {
        Debug.Log("回避状態に入った");
    }

    public override void Update()
    {
        // 回避中の処理をここに追加する
    }

    public override void Exit()
    {
        Debug.Log("回避状態から抜けた");
    }
}
