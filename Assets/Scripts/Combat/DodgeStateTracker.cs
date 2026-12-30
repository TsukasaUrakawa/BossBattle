using System;

/// <summary>
/// 回避のライフサイクル（経過時間・無敵ON/OFF・終了・クールタイム）を一元管理する純粋C#クラス（MonoBehaviour非依存・EditModeテスト対応）
/// </summary>
public class DodgeStateTracker : IInvincible
{
    /// <summary>
    /// 現在回避中かどうかを取得する
    /// </summary>
    public bool IsDodging { get; private set; }

    /// <summary>
    /// 現在無敵状態かどうかを取得する（IInvincible 実装）
    /// </summary>
    public bool IsInvincible { get; private set; }

    /// <summary>
    /// 現在新たに回避を開始できる状態かどうかを取得する
    /// </summary>
    public bool CanStartDodge
    {
        get
        {
            // TODO: 回避中でなく、かつクールタイム残量が 0 以下であるかを判定する処理を実装
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 回避終了後の残りインターバル時間（秒）を取得する
    /// </summary>
    public float CooldownRemaining { get; private set; }

    /// <summary>
    /// 現在の回避開始からの経過時間（秒）を取得する
    /// </summary>
    public float ElapsedTime { get; private set; }

    /// <summary>
    /// 回避の全体時間（秒）
    /// </summary>
    private readonly float _dodgeDuration;

    /// <summary>
    /// 発動直後の無敵時間（秒）
    /// </summary>
    private readonly float _invincibleDuration;

    /// <summary>
    /// 回避終了後の連続回避インターバル（秒）
    /// </summary>
    private readonly float _dodgeCooldown;

    /// <summary>
    /// 回避が開始されたときに発火するイベント（将来のアニメーション・SE・VFX連携用）
    /// </summary>
    public event Action OnDodgeStarted;

    /// <summary>
    /// 回避が終了または強制中断されたときに発火するイベント（ステート復帰・演出終了用）
    /// </summary>
    public event Action OnDodgeEnded;

    /// <summary>
    /// 無敵状態が切り替わったときに発火するイベント（true: 無敵開始 / false: 無敵終了）
    /// </summary>
    public event Action<bool> OnInvincibilityChanged;

    /// <summary>
    /// DodgeStateTracker を初期化する
    /// </summary>
    /// <param name="dodgeDuration">回避の全体時間（秒）。仕様既定値は 0.45秒</param>
    /// <param name="invincibleDuration">発動直後の無敵時間（秒）。仕様既定値は 0.30秒</param>
    /// <param name="dodgeCooldown">回避終了後のインターバル（秒）。仕様既定値は 0.20秒</param>
    public DodgeStateTracker(float dodgeDuration = 0.45f, float invincibleDuration = 0.30f, float dodgeCooldown = 0.20f)
    {
        // TODO: 引数の妥当性チェック（0以下・無敵時間超過の補正など）と各フィールド初期化を実装
        throw new NotImplementedException();
    }

    /// <summary>
    /// 回避の開始を試みる
    /// </summary>
    /// <returns>回避を開始できた場合は true、開始不可（回避中・クールタイム中など）の場合は false</returns>
    public bool TryStartDodge()
    {
        // TODO: CanStartDodge を確認し、可能なら IsDodging / IsInvincible を true、ElapsedTime を 0 にして OnDodgeStarted と OnInvincibilityChanged(true) を発火する処理を実装
        throw new NotImplementedException();
    }

    /// <summary>
    /// 経過時間に応じて回避タイマー・無敵解除・終了判定、および非回避中のインターバル減算を更新する
    /// </summary>
    /// <param name="deltaTime">フレーム経過時間（秒）</param>
    public void Tick(float deltaTime)
    {
        // TODO: 回避中は ElapsedTime を加算し、無敵時間到達で IsInvincible を false（OnInvincibilityChanged(false)）、全体時間到達で回避終了・クールタイム開始（OnDodgeEnded）を実装
        // TODO: 非回避中かつクールタイム残りがある場合は CooldownRemaining を減算し、0未満にならないよう下限クランプする処理を実装
        throw new NotImplementedException();
    }

    /// <summary>
    /// ステート Exit 時や被弾・強制中断時に回避状態と無敵フラグを確実に解除する
    /// </summary>
    public void ForceCancel()
    {
        // TODO: 無敵中なら IsInvincible を false（OnInvincibilityChanged(false)）、回避中なら IsDodging を false・ElapsedTime を 0・クールタイム開始・OnDodgeEnded 発火を実装
        throw new NotImplementedException();
    }
}
