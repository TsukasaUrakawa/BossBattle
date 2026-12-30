/// <summary>
/// 無敵状態を外部（将来のボス攻撃・ダメージ判定など）から疎結合に参照するためのインターフェース
/// </summary>
public interface IInvincible
{
    /// <summary>
    /// 現在無敵状態かどうかを取得する
    /// </summary>
    bool IsInvincible { get; }
}
