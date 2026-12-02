using UnityEngine;

public class GameClock : IClock
{
    public float CombatTime { get; private set; } = 0f;
    public float CombatDelta { get; private set; } = 0f;
    public double RealTime { get; private set; } = 0.0;

    private float _standardCombatTime;
    private double _standardRealTime;

    /// <summary>
    /// 実時間を進め、戦闘進行中は戦闘時間も進める
    /// </summary>
    /// <param name="realDeltaSeconds">実時刻に加算する秒数</param>
    /// <param name="combatRunning">戦闘中かどうかを示すフラグ</param>
    public void Advance(double realDeltaSeconds, bool combatRunning)
    {
        RealTime += realDeltaSeconds;
        if (combatRunning)
        {
            CombatTime += (float)realDeltaSeconds;
            CombatDelta = (float)realDeltaSeconds;
        }
        else
        {
            CombatDelta = 0f;
        }
    }

    public void ResetAttempt()
    {
        _standardRealTime = RealTime;
        _standardCombatTime = CombatTime;
    }

    public float GetAttemptElapsed()
    {
        return CombatTime - _standardCombatTime;
    }
}
