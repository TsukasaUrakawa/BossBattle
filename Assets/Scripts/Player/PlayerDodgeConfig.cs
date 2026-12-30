using System;
using UnityEngine;

/// <summary>
/// 回避入力時に移動入力が無い場合のフォールバック方向
/// </summary>
public enum DodgeFallbackDirection
{
    /// <summary>
    /// キャラクターの前方へ回避する
    /// </summary>
    Forward,

    /// <summary>
    /// キャラクターの後方へ回避する
    /// </summary>
    Backward
}

/// <summary>
/// プレイヤーの回避パラメータを Inspector / アセットで管理する ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "PlayerDodgeConfig", menuName = "BossBattle/Player/Dodge Config")]
public class PlayerDodgeConfig : ScriptableObject
{
    [Header("回避距離（m）")]
    [SerializeField] private float _dodgeDistance = 4.0f;

    [Header("回避の全体時間（秒）")]
    [SerializeField] private float _dodgeDuration = 0.45f;

    [Header("発動直後の無敵時間（秒）")]
    [SerializeField] private float _invincibleDuration = 0.30f;

    [Header("回避終了後の連続回避インターバル（秒）")]
    [SerializeField] private float _dodgeCooldown = 0.20f;

    [Header("無入力時のフォールバック回避方向")]
    [SerializeField] private DodgeFallbackDirection _fallbackDirection = DodgeFallbackDirection.Forward;

    /// <summary>
    /// 回避距離（m）を取得する
    /// </summary>
    public float DodgeDistance => _dodgeDistance;

    /// <summary>
    /// 回避の全体時間（秒）を取得する
    /// </summary>
    public float DodgeDuration => _dodgeDuration;

    /// <summary>
    /// 発動直後の無敵時間（秒）を取得する
    /// </summary>
    public float InvincibleDuration => _invincibleDuration;

    /// <summary>
    /// 回避終了後の連続回避インターバル（秒）を取得する
    /// </summary>
    public float DodgeCooldown => _dodgeCooldown;

    /// <summary>
    /// 無入力時のフォールバック回避方向を取得する
    /// </summary>
    public DodgeFallbackDirection FallbackDirection => _fallbackDirection;

    /// <summary>
    /// 回避の基本移動速度（m/s）を取得する
    /// </summary>
    public float DodgeSpeed
    {
        get
        {
            // TODO: _dodgeDuration が 0 以下の場合の安全対策を含め、_dodgeDistance / _dodgeDuration を計算する処理を実装
            throw new NotImplementedException();
        }
    }

    private void OnValidate()
    {
        // TODO: Inspector 入力ミス防止のため、距離・全体時間・クールタイムの 0 以下補正、および無敵時間が全体時間を超えないようクランプする処理を実装
    }
}
