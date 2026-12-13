using UnityEngine;

/// <summary>
/// カーソルの表示・非表示を制御するクラス
/// </summary>
public class CursorController : MonoBehaviour
{
    private void Start()
    {
        LockCursor();
    }

    /// <summary>
    /// カーソルをロックして非表示にする
    /// </summary>
    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// カーソルのロックを解除して表示する
    /// </summary>
    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
