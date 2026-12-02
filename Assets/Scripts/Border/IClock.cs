/// <summary>
/// 時刻を読むだけの依存に差し替え可能にするインターフェース
/// </summary>
public interface IClock
{
    /// <summary>
    /// 今の戦闘時間を返す読み取り専用プロパティ
    /// </summary>
    float CombatTime { get; }

    /// <summary>
    /// 今の実時間を返す読み取り専用プロパティ
    /// </summary>
    double RealTime { get; }
}
