using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Scripts.Tools.Base
{
    public static class UpdateService
    {
        private static readonly HashSet<Action<float>> _registeredDeltaUpdateMethods = new();
        private static readonly HashSet<Action<float>> _registeredFixedUpdateMethods = new();
        private static readonly HashSet<Action> _registeredUpdateMethods = new();
        private static readonly HashSet<Action> _registeredLateUpdateMethods = new();

        static UpdateService()
        {
            UpdateRunner updater = new GameObject("UpdateService").AddComponent<UpdateRunner>();
            updater.hideFlags = HideFlags.HideAndDontSave;
            Object.DontDestroyOnLoad(updater.gameObject);
        }

        private static event Action<float> OnDeltaUpdate;
        private static event Action<float> OnFixedUpdate;
        private static event Action OnUpdate;
        private static event Action OnLateUpdate;

        public static void RegisterUpdate(Action<float> updateMethod)
        {
            if (_registeredDeltaUpdateMethods.Add(updateMethod))
            {
                OnDeltaUpdate += updateMethod;
            }
        }

        public static void RegisterUpdate(Action updateMethod)
        {
            if (_registeredUpdateMethods.Add(updateMethod))
            {
                OnUpdate += updateMethod;
            }
        }

        public static void RegisterFixedUpdate(Action<float> updateMethod)
        {
            if (_registeredFixedUpdateMethods.Add(updateMethod))
            {
                OnFixedUpdate += updateMethod;
            }
        }

        public static void RegisterLateUpdate(Action updateMethod)
        {
            if (_registeredLateUpdateMethods.Add(updateMethod))
            {
                OnLateUpdate += updateMethod;
            }
        }

        public static void UnregisterUpdate(Action<float> updateMethod)
        {
            if (_registeredDeltaUpdateMethods.Remove(updateMethod))
            {
                OnDeltaUpdate -= updateMethod;
            }
        }

        public static void UnregisterUpdate(Action updateMethod)
        {
            if (_registeredUpdateMethods.Remove(updateMethod))
            {
                OnUpdate -= updateMethod;
            }
        }

        public static void UnregisterFixedUpdate(Action<float> updateMethod)
        {
            if (_registeredFixedUpdateMethods.Remove(updateMethod))
            {
                OnFixedUpdate -= updateMethod;
            }
        }

        public static void UnregisterLateUpdate(Action updateMethod)
        {
            if (_registeredLateUpdateMethods.Remove(updateMethod))
            {
                OnLateUpdate -= updateMethod;
            }
        }

        private class UpdateRunner : MonoBehaviour
        {
            private void Update()
            {
                OnDeltaUpdate?.Invoke(Time.deltaTime);
                OnUpdate?.Invoke();
            }

            private void FixedUpdate()
            {
                OnFixedUpdate?.Invoke(Time.fixedDeltaTime);
            }

            private void LateUpdate()
            {
                OnLateUpdate?.Invoke();
            }
        }
    }
}
