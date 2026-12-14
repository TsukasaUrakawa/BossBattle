using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// ステートマシンを管理するクラス
/// </summary>
public class StateMachine
{
    /// <summary>
    /// 現在のステートを保持する変数
    /// </summary>
    private IState _currentState;
    /// <summary>
    /// _currentStateの値を外部から取得するためのプロパティ
    /// </summary>
    public IState CurrentState => _currentState;
    /// <summary>
    /// 全てのステートを保持する辞書型の変数
    /// readonlyを使用することで、nullにならないことを保証する
    /// </summary>
    private readonly Dictionary<Type, IState> _states = new Dictionary<Type, IState>();

    /// <summary>
    /// ステートマシンを更新する
    /// </summary>
    public void Update()
    {
        _currentState?.Update();
    }

    /// <summary>
    /// ステートを切り替える
    /// </summary>
    /// <param name="newStateType">新しいステートの型</param>
    public void SwitchState(Type newStateType)
    {
        // 新しいステートの型がnullの場合は警告を出して処理を終了する
        if (newStateType == null)
        {
            Debug.LogWarning("新しいステートの型がnullです");
            return;
        }

        // 新しいステートの型が辞書に存在するか確認し、存在する場合はステートを切り替える
        if (_states.TryGetValue(newStateType, out IState newState))
        {
            // 新しいステートが現在のステートと同じ場合は警告を出して処理を終了する
            if (_currentState == newState)
            {
                Debug.LogWarning($"既にステート {newStateType} にいます");
                return;
            }

            // 現在のステートが存在する場合はExitメソッドを呼び出す
            _currentState?.Exit();

            _currentState = newState;
            _currentState.Enter();  // 新しいステートのEnterメソッドを呼び出す
        }
        else
        {
            Debug.LogWarning($"ステート {newStateType} が見つかりません");
        }
    }

    /// <summary>
    /// ステートを登録する
    /// </summary>
    /// <param name="state">ステートのインスタンス</param>
    public void RegisterState(IState state)
    {
        // ステートの型がnullの場合は警告を出して処理を終了する
        if (state == null)
        {
            Debug.LogWarning("ステートのインスタンスがnullです");
            return;
        }

        Type stateType = state.GetType();   // ステートの型を取得する

        // ステートの型が既に登録されている場合は警告を出して処理を終了する
        if (!_states.ContainsKey(stateType))
            _states.Add(stateType, state);
        else
            Debug.LogWarning($"ステート {stateType} は既に登録されています");
    }
}
