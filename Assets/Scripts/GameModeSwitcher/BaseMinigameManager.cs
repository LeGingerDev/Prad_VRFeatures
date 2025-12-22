using System.Collections;
using System.Collections.Generic;
using LGD.Core;
using LGD.Core.Events;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;

public abstract class BaseMinigameManager<T> : BaseBehaviour where T : MonoBehaviour
{
    [FoldoutGroup("Game Settings")]
    [SerializeField] protected float _gameDuration = 180f;

    [FoldoutGroup("Game Settings")]
    [SerializeField] protected bool _useTimer = true;

    [FoldoutGroup("Game Settings")]
    [SerializeField] protected float _timerUpdateInterval = 0.1f;

    [FoldoutGroup("Events")]
    [SerializeField] protected UnityEvent<GameInfoData> _onStateChanged;

    [FoldoutGroup("Events")]
    [SerializeField] protected UnityEvent _onAllObjectivesCompleted;

    [FoldoutGroup("Events")]
    [SerializeField] protected UnityEvent<float> _onTimerUpdated;

    [FoldoutGroup("Events")]
    [SerializeField] protected UnityEvent _onGameLost;

    [FoldoutGroup("Debug")]
    [SerializeField, ReadOnly] protected List<T> _activeObjectives = new List<T>();

    [FoldoutGroup("Debug")]
    [SerializeField, ReadOnly] protected int _initialObjectiveCount = 0;

    [FoldoutGroup("Debug")]
    [SerializeField, ReadOnly] protected int _completedObjectivesCount = 0;

    [FoldoutGroup("Debug")]
    [SerializeField, ReadOnly] protected float _currentTimeRemaining = 0f;

    [FoldoutGroup("Debug")]
    [SerializeField, ReadOnly] protected bool _isGameActive = false;

    protected Coroutine _timerCoroutine;

    protected abstract GameModes GetGameMode();

    protected virtual void Awake()
    {
        BroadcastStateChanged(new GameInfoData
        {
            completedCount = 0,
            totalCount = 0
        });
    }

    [Topic(GameModeEventIds.ON_GAMEMODE_STARTED)]
    public void OnMinigameStarted(object sender, GameModes mode)
    {
        if (mode != GetGameMode())
            return;
        
        Initialise();
        Publish(GameModeEventIds.ON_GAMEMODE_SCORE_UPDATED, GetCurrentGameInfo());
    }

    [Topic(GameModeEventIds.ON_GAMEMODE_ENDED)]
    public void OnMinigameEnded(object sender, GameModes mode)
    {
        if (mode != GetGameMode())
            return;

        Cleanup();
    }

    protected virtual void Initialise()
    {
        _activeObjectives = new List<T>(FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        _initialObjectiveCount = _activeObjectives.Count;
        _completedObjectivesCount = 0;
        _isGameActive = true;

        SubscribeToObjectives();

        BroadcastStateChanged(GetCurrentGameInfo());

        if (_useTimer)
        {
            StartTimer();
        }
    }

    protected virtual void Cleanup()
    {
        _isGameActive = false;
        StopTimer();
        UnsubscribeFromObjectives();
        _activeObjectives.Clear();
        _initialObjectiveCount = 0;
        _completedObjectivesCount = 0;
    }

    protected abstract void SubscribeToObjectives();
    protected abstract void UnsubscribeFromObjectives();

    protected void StartTimer()
    {
        if (_timerCoroutine != null)
        {
            StopCoroutine(_timerCoroutine);
        }

        _currentTimeRemaining = _gameDuration;
        _timerCoroutine = StartCoroutine(TimerCoroutine());
    }

    protected void StopTimer()
    {
        if (_timerCoroutine != null)
        {
            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        }
    }

    protected virtual IEnumerator TimerCoroutine()
    {
        _currentTimeRemaining = _gameDuration;
        BroadcastTimerUpdate(_currentTimeRemaining);

        while (_currentTimeRemaining > 0f && _isGameActive)
        {
            yield return new WaitForSeconds(_timerUpdateInterval);

            _currentTimeRemaining -= _timerUpdateInterval;

            if (_currentTimeRemaining < 0f)
            {
                _currentTimeRemaining = 0f;
            }

            BroadcastTimerUpdate(_currentTimeRemaining);
        }

        // Timer expired
        if (_isGameActive && _currentTimeRemaining <= 0f)
        {
            OnTimerExpired();
        }
    }

    protected virtual void OnTimerExpired()
    {
        if (!_isGameActive)
            return;

        _isGameActive = false;
        OnGameLost();
    }

    protected virtual void OnGameLost()
    {
        Debug.Log($"{GetGameMode()} minigame lost - Time ran out!");
        _onGameLost?.Invoke();
        Publish(GameModeEventIds.ON_GAMEMODE_LOST, GetGameMode());
        Publish(GameModeEventIds.ON_GAMEMODE_ENDED, GetGameMode());
    }

    protected void BroadcastTimerUpdate(float timeRemaining)
    {
        _onTimerUpdated?.Invoke(timeRemaining);

        Publish(GameModeEventIds.ON_GAMEMODE_TIMER_UPDATED, timeRemaining);
    }

    protected void HandleObjectiveCompleted(T objective)
    {
        if (!_isGameActive)
        {
            Debug.LogWarning($"Objective completed but game is not active for {GetGameMode()}");
            return;
        }

        if (_activeObjectives.Contains(objective))
        {
            _activeObjectives.Remove(objective);
        }

        _completedObjectivesCount++;

        OnObjectiveCompletedSpecific(objective);

        BroadcastStateChanged(GetCurrentGameInfo());

        if (_activeObjectives.Count == 0)
        {
            OnAllObjectivesComplete();
        }
    }

    protected virtual void OnObjectiveCompletedSpecific(T objective)
    {
        // Override in derived classes for specific behavior
    }

    protected virtual void OnAllObjectivesComplete()
    {
        if (!_isGameActive)
            return;

        _isGameActive = false;
        StopTimer();

        Debug.Log($"{GetGameMode()} minigame won - All objectives completed!");
        _onAllObjectivesCompleted?.Invoke();
        Publish(GameModeEventIds.ON_GAMEMODE_ENDED, GetGameMode());
    }

  protected void BroadcastStateChanged(GameInfoData data)
{
    _onStateChanged?.Invoke(data);
    Publish(GameModeEventIds.ON_GAMEMODE_SCORE_UPDATED, data); // Add this line
}

    public GameInfoData GetCurrentGameInfo()
    {
        return new GameInfoData
        {
            completedCount = _completedObjectivesCount,
            totalCount = _initialObjectiveCount
        };
    }

    public int GetCompletedCount()
    {
        return _completedObjectivesCount;
    }

    public int GetTotalCount()
    {
        return _initialObjectiveCount;
    }

    public int GetRemainingCount()
    {
        return _activeObjectives.Count;
    }

    public float GetGameDuration()
    {
        return _gameDuration;
    }

    public float GetTimeRemaining()
    {
        return _currentTimeRemaining;
    }

    public bool IsGameActive()
    {
        return _isGameActive;
    }

    [FoldoutGroup("Testing")]
    [Button("Get Current Info")]
    protected void TestGetCurrentInfo()
    {
        GameInfoData info = GetCurrentGameInfo();
        Debug.Log($"Completed: {info.completedCount}/{info.totalCount}, Time Remaining: {_currentTimeRemaining:F1}s, Game Active: {_isGameActive}");
    }

    [FoldoutGroup("Testing")]
    [Button("Add 10 Seconds")]
    protected void TestAddTime()
    {
        if (_isGameActive)
        {
            _currentTimeRemaining += 10f;
            Debug.Log($"Added 10 seconds. New time: {_currentTimeRemaining:F1}s");
        }
        else
        {
            Debug.LogWarning("Cannot add time - game is not active");
        }
    }

    [FoldoutGroup("Testing")]
    [Button("Set Time To 5 Seconds")]
    protected void TestSetTimeLow()
    {
        if (_isGameActive)
        {
            _currentTimeRemaining = 5f;
            Debug.Log("Time set to 5 seconds");
        }
        else
        {
            Debug.LogWarning("Cannot set time - game is not active");
        }
    }

    [FoldoutGroup("Testing")]
    [Button("Force Game Lost")]
    protected void TestForceLose()
    {
        if (_isGameActive)
        {
            _currentTimeRemaining = 0f;
            OnTimerExpired();
        }
        else
        {
            Debug.LogWarning("Cannot force lose - game is not active");
        }
    }

    [FoldoutGroup("Testing")]
    [Button("Force Game Won")]
    protected void TestForceWin()
    {
        if (_isGameActive)
        {
            OnAllObjectivesComplete();
        }
        else
        {
            Debug.LogWarning("Cannot force win - game is not active");
        }
    }
}