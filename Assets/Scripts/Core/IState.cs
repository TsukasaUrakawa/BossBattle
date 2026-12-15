/// <summary>
/// 全てのステートが実装するインターフェース
/// </summary>
public interface IState
{
    /// <summary>
    /// ステートに入ったときに呼び出されるメソッド
    /// </summary>
    void Enter();

    /// <summary>
    /// ステートが更新されるときに呼び出されるメソッド
    /// </summary>
    void Update();

    /// <summary>
    /// ステートから抜けるときに呼び出されるメソッド
    /// </summary>
    void Exit();
}
