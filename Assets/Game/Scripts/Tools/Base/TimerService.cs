using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Scripts.Tools.Base
{
    [Preserve]
    public static class TimerService
    {
        private static readonly Dictionary<string, TimerData> _activeTimers = new();
        private static readonly Dictionary<object, TimerData> _ownerTimers = new();

        /// <summary>
        /// Starts a simple timer that executes onComplete after the specified duration.
        /// </summary>
        /// <param name="duration">Timer duration in seconds</param>
        /// <param name="onComplete">Callback invoked when the timer completes</param>
        /// <param name="owner">Timer owner (usually a MonoBehaviour). Used for group timer management</param>
        /// <param name="isLooping">If true, the timer will restart after completion</param>
        public static void StartTimer(
            float duration,
            Action onComplete,
            object owner = null,
            bool isLooping = false)
        {
            if (onComplete == null)
            {
                return;
            }

            string key = GetTimerKey(owner, onComplete, null);

            if (_activeTimers.ContainsKey(key))
            {
                _activeTimers[key].Duration = duration;
                _activeTimers[key].Elapsed = 0f;
                _activeTimers[key].IsLooping = isLooping;
                _activeTimers[key].IsPaused = false;

                return;
            }

            TimerData timerData = new()
            {
                Duration = duration,
                Elapsed = 0f,
                OnComplete = onComplete,
                IsLooping = isLooping,
                Owner = owner,
            };

            _activeTimers.Add(key, timerData);
        }

        /// <summary>
        /// Starts an infinite timer associated with the specified owner.
        /// Useful for tracking time per object without a completion callback.
        /// </summary>
        /// <param name="owner">Timer owner (usually a MonoBehaviour)</param>
        public static void StartTimer(object owner)
        {
            if (owner == null)
            {
                return;
            }

            if (_ownerTimers.ContainsKey(owner))
            {
                _ownerTimers[owner].Elapsed = 0f;
                _ownerTimers[owner].IsPaused = false;

                return;
            }

            TimerData timerData = new()
            {
                Duration = float.MaxValue,
                Elapsed = 0f,
                OnComplete = null,
                IsLooping = true,
                Owner = owner,
            };

            _ownerTimers.Add(owner, timerData);
        }

        /// <summary>
        /// Starts a timer with real-time progress updates.
        /// The timer invokes onUpdate every frame with progress value from 0 to 1,
        /// and calls onComplete when finished.
        /// </summary>
        /// <param name="duration">Timer duration in seconds</param>
        /// <param name="onComplete">Callback invoked when the timer completes</param>
        /// <param name="onUpdate">Callback invoked every frame with progress value (0 to 1)</param>
        /// <param name="owner">Timer owner (usually a MonoBehaviour). Used for group timer management</param>
        /// <param name="isLooping">If true, the timer will restart after completion</param>
        public static void StartTimerWithUpdate(
            float duration,
            Action<float, float> onUpdate,
            Action onComplete = null,
            object owner = null,
            bool isLooping = false)
        {
            if (onUpdate == null)
            {
                return;
            }

            string key = GetTimerKey(owner, onComplete, onUpdate);

            if (_activeTimers.ContainsKey(key))
            {
                _activeTimers[key].Duration = duration;
                _activeTimers[key].Elapsed = 0f;
                _activeTimers[key].IsLooping = isLooping;
                _activeTimers[key].IsPaused = false;
                _activeTimers[key].OnUpdate = onUpdate;

                return;
            }

            TimerData timerData = new()
            {
                Duration = duration,
                Elapsed = 0f,
                OnComplete = onComplete,
                OnUpdate = onUpdate,
                IsLooping = isLooping,
                Owner = owner,
            };

            _activeTimers.Add(key, timerData);
        }

        /// <summary>
        /// Returns the elapsed time for a specific timer identified by owner and completion callback.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <param name="onComplete">Completion callback used as timer identifier</param>
        /// <returns>Elapsed time in seconds, or -1 if timer doesn't exist</returns>
        public static float GetElapsedTime(object owner, Action onComplete)
        {
            string key = GetTimerKey(owner, onComplete, null);

            return _activeTimers.ContainsKey(key) ? _activeTimers[key].Elapsed : -1f;
        }

        /// <summary>
        /// Returns the elapsed time for an owner-based timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <returns>Elapsed time in seconds, or -1 if timer doesn't exist</returns>
        public static float GetElapsedTime(object owner)
        {
            if (owner == null)
            {
                return -1f;
            }

            return _ownerTimers.ContainsKey(owner) ? _ownerTimers[owner].Elapsed : -1f;
        }

        /// <summary>
        /// Returns the remaining time for a specific timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <param name="onComplete">Completion callback used as timer identifier</param>
        /// <returns>Remaining time in seconds, or -1 if timer doesn't exist</returns>
        public static float GetRemainingTime(object owner, Action onComplete)
        {
            string key = GetTimerKey(owner, onComplete, null);

            if (_activeTimers.ContainsKey(key) == false)
            {
                return -1f;
            }

            TimerData timer = _activeTimers[key];

            return Mathf.Max(0f, timer.Duration - timer.Elapsed);
        }

        /// <summary>
        /// Checks whether a specific timer (identified by owner and callback) exists and is active.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <param name="onComplete">Completion callback used as timer identifier</param>
        /// <returns>True if timer exists, false otherwise</returns>
        public static bool IsTimerExists(object owner, Action onComplete)
        {
            string key = GetTimerKey(owner, onComplete, null);

            return _activeTimers.ContainsKey(key);
        }

        /// <summary>
        /// Checks whether an owner-based timer exists and is active.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <returns>True if timer exists, false otherwise</returns>
        public static bool IsTimerExists(object owner)
        {
            if (owner == null)
            {
                return false;
            }

            return _ownerTimers.ContainsKey(owner);
        }

        /// <summary>
        /// Pauses a specific timer. The timer's elapsed time will not increase while paused.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <param name="onComplete">Completion callback used as timer identifier</param>
        public static void PauseTimer(object owner, Action onComplete)
        {
            string key = GetTimerKey(owner, onComplete, null);

            if (_activeTimers.ContainsKey(key))
            {
                _activeTimers[key].IsPaused = true;
            }
        }

        /// <summary>
        /// Pauses an owner-based timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        public static void PauseTimer(object owner)
        {
            if (owner == null)
            {
                return;
            }

            if (_ownerTimers.ContainsKey(owner))
            {
                _ownerTimers[owner].IsPaused = true;
            }
        }

        /// <summary>
        /// Resumes a previously paused specific timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <param name="onComplete">Completion callback used as timer identifier</param>
        public static void ResumeTimer(object owner, Action onComplete)
        {
            string key = GetTimerKey(owner, onComplete, null);

            if (_activeTimers.ContainsKey(key))
            {
                _activeTimers[key].IsPaused = false;
            }
        }

        /// <summary>
        /// Resumes a previously paused owner-based timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        public static void ResumeTimer(object owner)
        {
            if (owner == null)
            {
                return;
            }

            if (_ownerTimers.ContainsKey(owner))
            {
                _ownerTimers[owner].IsPaused = false;
            }
        }

        /// <summary>
        /// Stops and removes a specific timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <param name="onComplete">Completion callback used as timer identifier</param>
        public static void StopTimer(object owner, Action onComplete)
        {
            string key = GetTimerKey(owner, onComplete, null);

            if (_activeTimers.ContainsKey(key))
            {
                _activeTimers.Remove(key);
            }
        }

        /// <summary>
        /// Stops and removes an owner-based timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        public static void StopTimer(object owner)
        {
            if (owner == null)
            {
                return;
            }

            if (_ownerTimers.ContainsKey(owner))
            {
                _ownerTimers.Remove(owner);
            }
        }

        /// <summary>
        /// Stops all timers associated with the specified owner.
        /// Removes both specific timers and owner-based timers for this owner.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        public static void StopAllTimersForOwner(object owner)
        {
            List<string> keysToRemove = new();

            foreach (KeyValuePair<string, TimerData> pair in _activeTimers)
            {
                if (pair.Value.Owner == owner)
                {
                    keysToRemove.Add(pair.Key);
                }
            }

            foreach (string key in keysToRemove)
            {
                _activeTimers.Remove(key);
            }

            if (_ownerTimers.ContainsKey(owner))
            {
                _ownerTimers.Remove(owner);
            }
        }

        /// <summary>
        /// Pauses all active timers (both specific and owner-based).
        /// </summary>
        public static void PauseAllTimers()
        {
            foreach (TimerData timer in _activeTimers.Values)
            {
                timer.IsPaused = true;
            }

            foreach (TimerData timer in _ownerTimers.Values)
            {
                timer.IsPaused = true;
            }
        }

        /// <summary>
        /// Resumes all paused timers (both specific and owner-based).
        /// </summary>
        public static void ResumeAllTimers()
        {
            foreach (TimerData timer in _activeTimers.Values)
            {
                timer.IsPaused = false;
            }

            foreach (TimerData timer in _ownerTimers.Values)
            {
                timer.IsPaused = false;
            }
        }

        /// <summary>
        /// Stops and removes all timers (both specific and owner-based).
        /// </summary>
        public static void StopAllTimers()
        {
            _activeTimers.Clear();
            _ownerTimers.Clear();
        }

        /// <summary>
        /// Changes the duration of an existing specific timer.
        /// </summary>
        /// <param name="owner">Timer owner</param>
        /// <param name="onComplete">Completion callback used as timer identifier</param>
        /// <param name="newDuration">New duration in seconds</param>
        /// <param name="resetElapsed">If true, resets elapsed time to 0</param>
        public static void SetTimerDuration(
            object owner,
            Action onComplete,
            float newDuration,
            bool resetElapsed = false)
        {
            string key = GetTimerKey(owner, onComplete, null);

            if (_activeTimers.ContainsKey(key) == false)
            {
                return;
            }

            _activeTimers[key].Duration = newDuration;

            if (resetElapsed)
            {
                _activeTimers[key].Elapsed = 0f;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            TimerComponent timer = new GameObject("TimerSystem").AddComponent<TimerComponent>();
            UnityEngine.Object.DontDestroyOnLoad(timer);
        }

        private static string GetTimerKey(object owner, Action onComplete, Action<float, float> onUpdate)
        {
            return $"{owner?.GetHashCode() ?? 0f}_{onComplete?.GetHashCode() ?? 0f}_{onUpdate?.GetHashCode() ?? 0f}";
        }

        private class TimerData
        {
            public float Duration;
            public float Elapsed;
            public Action OnComplete;
            public Action<float, float> OnUpdate;
            public bool IsLooping;
            public bool IsPaused;
            public object Owner;
        }

        private class TimerComponent : MonoBehaviour
        {
            private readonly List<TimerData> _timersToRemove = new();

            private void Update()
            {
                UpdateTimers(Time.deltaTime);
            }

            private void UpdateTimers(float deltaTime)
            {
                _timersToRemove.Clear();

                List<string> keys = new(_activeTimers.Keys);

                for (int i = keys.Count - 1; i >= 0f; i--)
                {
                    string key = keys[i];

                    if (_activeTimers.TryGetValue(key, out TimerData timer) == false)
                    {
                        continue;
                    }

                    if (timer.IsPaused)
                    {
                        continue;
                    }

                    timer.Elapsed += deltaTime;

                    if (timer.OnUpdate != null)
                    {
                        float progress = Mathf.Clamp01(timer.Elapsed / timer.Duration);
                        timer.OnUpdate.Invoke(deltaTime, progress);
                    }

                    if (timer.Elapsed < timer.Duration)
                    {
                        continue;
                    }

                    timer.OnComplete?.Invoke();

                    if (timer.IsLooping)
                    {
                        timer.Elapsed = 0f;
                    }
                    else
                    {
                        _timersToRemove.Add(timer);
                    }
                }

                List<object> ownerKeys = new(_ownerTimers.Keys);

                for (int i = ownerKeys.Count - 1; i >= 0f; i--)
                {
                    object key = ownerKeys[i];

                    if (_ownerTimers.TryGetValue(key, out TimerData timer) == false)
                    {
                        continue;
                    }

                    if (timer.IsPaused)
                    {
                        continue;
                    }

                    timer.Elapsed += deltaTime;
                }

                foreach (TimerData timer in _timersToRemove)
                {
                    _activeTimers.Remove(GetTimerKey(timer.Owner, timer.OnComplete, timer.OnUpdate));
                }
            }
        }
    }
}