using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーの入力を読み取るクラス
/// </summary>
public class PlayerInputReader : MonoBehaviour, GameInputActions.IPlayerActions
{
    /// <summary>
    /// 移動入力を取得するプロパティ
    /// </summary>
    public Vector2 MoveInput { get; private set; }
    /// <summary>
    /// ダッシュ中かどうかを取得するプロパティ
    /// </summary>
    public bool IsDashing { get; private set; }
    /// <summary>
    /// ジャンプ入力が押されたときに発火するイベント
    /// </summary>
    public event Action OnJumpPressed;
    /// <summary>
    /// 攻撃入力が押されたときに発火するイベント
    /// </summary>
    public event Action OnAttackPressed;
    /// <summary>
    /// 回避入力が押されたときに発火するイベント
    /// </summary>
    public event Action OnDodgePressed;
    /// <summary>
    /// 防御魔法入力が押されたときに発火するイベント
    /// </summary>
    public event Action OnDefenseMagicPressed;
    /// <summary>
    /// アルティメット入力が押されたときに発火するイベント
    /// </summary>
    public event Action OnUltimatePressed;
    /// <summary>
    /// プレイヤーの入力アクションを管理するクラス
    /// </summary>
    private GameInputActions _inputActions;

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnAttackPressed?.Invoke();
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            IsDashing = true;
        }
        else if (context.canceled)
        {
            IsDashing = false;
        }
    }

    public void OnDefenseMagic(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnDefenseMagicPressed?.Invoke();
        }
    }

    public void OnDodge(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnDodgePressed?.Invoke();
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnJumpPressed?.Invoke();
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {

    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    public void OnUltimate(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnUltimatePressed?.Invoke();
        }
    }

    private void OnEnable()
    {
        // _inputActionsがnullの場合は新しいGameInputActionsインスタンスを作成
        if (_inputActions == null)
            _inputActions = new GameInputActions();

        _inputActions.Player.SetCallbacks(this);    // プレイヤーの入力アクションにこのクラスをコールバックとして設定
        _inputActions.Player.Enable();              // プレイヤーの入力アクションを有効化
    }

    private void OnDisable()
    {
        // _inputActionsがnullの場合は処理を抜ける
        if (_inputActions == null)
            return;

        _inputActions.Player.SetCallbacks(null);    // コールバックを解除
        _inputActions.Player.Disable();             // プレイヤーの入力アクションを無効化
        MoveInput = Vector2.zero;                   // 移動入力をリセット
        IsDashing = false;                          // ダッシュ状態をリセット
    }

    private void OnDestroy()
    {
        _inputActions?.Dispose();
    }
}
