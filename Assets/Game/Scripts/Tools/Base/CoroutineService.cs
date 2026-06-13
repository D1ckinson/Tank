using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Scripts.Tools.Base
{
    public static class CoroutineService
    {
        private static readonly Dictionary<object, List<Coroutine>> _trackedCoroutines = new();

        private static CoroutineRunner _runner;

        public static Coroutine StartCoroutine(IEnumerator routine, object owner = null)
        {
            Coroutine coroutine = _runner.StartCoroutine(routine);

            if (owner != null)
            {
                TrackCoroutine(owner, coroutine);
            }

            return coroutine;
        }

        public static void StopCoroutine(Coroutine coroutine, object owner = null)
        {
            if (coroutine != null)
            {
                _runner.StopCoroutine(coroutine);

                if (owner != null)
                {
                    UntrackCoroutine(owner, coroutine);
                }
            }
        }

        public static void StopAllCoroutines(object owner)
        {
            if (owner == null
                || _runner == null
                || _trackedCoroutines.TryGetValue(owner, out List<Coroutine> coroutines) == false)
            {
                return;
            }

            foreach (Coroutine coroutine in coroutines)
            {
                if (coroutine != null)
                {
                    _runner.StopCoroutine(coroutine);
                }
            }

            coroutines.Clear();
            _trackedCoroutines.Remove(owner);
        }

        public static Coroutine DelayedAction(float delay, Action action, object owner = null)
        {
            return StartCoroutine(DelayedActionRoutine(delay, action), owner);
        }

        public static Coroutine RepeatAction(float interval, Action action, int repeatCount = -1, object owner = null)
        {
            return StartCoroutine(RepeatActionRoutine(interval, action, repeatCount), owner);
        }

        private static IEnumerator DelayedActionRoutine(float delay, Action action)
        {
            yield return new WaitForSeconds(delay);

            action?.Invoke();
        }

        private static IEnumerator RepeatActionRoutine(float interval, Action action, int repeatCount)
        {
            int count = 0;
            WaitForSeconds wait = new(interval);

            while (repeatCount == -1 || count < repeatCount)
            {
                yield return wait;

                action?.Invoke();
                count++;
            }
        }

        private static void TrackCoroutine(object owner, Coroutine coroutine)
        {
            if (_trackedCoroutines.ContainsKey(owner) == false)
            {
                _trackedCoroutines[owner] = new List<Coroutine>();
            }

            _trackedCoroutines[owner].Add(coroutine);
        }

        private static void UntrackCoroutine(object owner, Coroutine coroutine)
        {
            if (_trackedCoroutines.TryGetValue(owner, out List<Coroutine> coroutines))
            {
                coroutines.Remove(coroutine);

                if (coroutines.Count == 0)
                {
                    _trackedCoroutines.Remove(owner);
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            _runner = new GameObject("CoroutineService").AddComponent<CoroutineRunner>();
            Object.DontDestroyOnLoad(_runner.gameObject);
        }

        private class CoroutineRunner : MonoBehaviour { }
    }
}