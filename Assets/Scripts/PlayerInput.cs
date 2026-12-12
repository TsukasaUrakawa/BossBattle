using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーの入力を受け取るための構造体
/// </summary>
public struct PlayerInput
{
    /// <summary>
    /// InputSystemからの移動入力を受け取るための変数
    /// </summary>
    public Vector2 MoveInput;

    /// <summary>
    /// PlayerInputのコンストラクタ
    /// </summary>
    /// <param name="moveInput"></param>
    public PlayerInput(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }
}
