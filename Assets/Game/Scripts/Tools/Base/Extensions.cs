using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets.Scripts.Tools.Base
{
    public static class Extensions
    {
        private const float RoundThreshold = 1000f;
        private const string EmptyDecimal = ".0";
        private const string FormatF1 = "F1";

        private static readonly string[] _suffixes = { string.Empty, "K", "M", "B", "T" };

        public static bool IsNull<T>(this T argument)
        {
            return argument == null;
        }

        public static bool IsNotNull<T>(this T argument)
        {
            return argument != null;
        }

        public static int ParseOrThrow(this string argument)
        {
            if (int.TryParse(argument, out var result))
            {
                return result;
            }

            throw new ArgumentException();
        }

        public static TValue GetValueOrThrow<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
        {
            if (dictionary.TryGetValue(key, out TValue value))
            {
                return value;
            }

            throw new KeyNotFoundException();
        }

        public static bool Compare(this Vector2 v1, Vector2 v2, int accuracy)
        {
            bool x = (int)(v1.x * accuracy) == (int)(v2.x * accuracy);
            bool y = (int)(v1.y * accuracy) == (int)(v2.y * accuracy);

            return x && y;
        }

        public static T GetComponentOrThrow<T>(this Component component)
        {
            if (component.TryGetComponent(out T value))
            {
                return value;
            }

            throw new MissingComponentException();
        }

        public static T GetComponentInChildrenOrThrow<T>(this Component component)
        {
            return component.GetComponentInChildren<T>() ?? throw new MissingComponentException();
        }

        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            foreach (T item in collection)
            {
                action?.Invoke(item);
            }
        }

        public static void ForEachValues<TKey, TValue>(this Dictionary<TKey, TValue> pairs, Action<TValue> action)
        {
            foreach (TValue item in pairs.Values)
            {
                action?.Invoke(item);
            }
        }

        public static void ForEachKeys<TKey, TValue>(this Dictionary<TKey, TValue> pairs, Action<TKey> action)
        {
            foreach (TKey item in pairs.Keys)
            {
                action?.Invoke(item);
            }
        }

        public static string ToWrapText(this IEnumerable<string> strings)
        {
            return string.Join(Environment.NewLine, strings);
        }

        public static void PlayAsNew(this Animator animator, int hash, int layer = 0)
        {
            animator.Play(hash, layer, 0);
        }

        public static int GetLastIndex<T>(this ICollection<T> collection)
        {
            return collection.Count - 1;
        }

        public static bool Contains(this LayerMask mask, int layer)
        {
            return (mask.value & 1 << layer) != 0;
        }

        public static void SetActive(this Component component, bool isActive)
        {
            component.gameObject.SetActive(isActive);
        }

        public static bool IsActive(this Component component)
        {
            return component.gameObject.activeSelf;
        }

        public static bool IsNotActive(this Component component)
        {
            return component.gameObject.activeSelf == false;
        }

        public static void Subscribe(this Button button, UnityAction action)
        {
            button.onClick.AddListener(action);
        }

        public static void Subscribe(this Button button, params UnityAction[] actions)
        {
            foreach (UnityAction action in actions)
            {
                button.onClick.AddListener(action);
            }
        }

        public static void SetColor(this Button button, Color color)
        {
            const float HighlightedMultiplier = 1.2f;
            const float PressedMultiplier = 0.8f;
            const float DisabledMultiplier = 0.5f;

            ColorBlock colors = button.colors;

            colors.normalColor = color;
            colors.highlightedColor = color * HighlightedMultiplier;
            colors.pressedColor = color * PressedMultiplier;
            colors.selectedColor = color;
            colors.disabledColor = color * DisabledMultiplier;

            button.colors = colors;
        }

        public static void UnsubscribeAll(this Button button)
        {
            button.onClick.RemoveAllListeners();
        }

        public static void Unsubscribe(this Button button, UnityAction action)
        {
            button.onClick.RemoveListener(action);
        }

        public static void Unsubscribe(this Button button, params UnityAction[] actions)
        {
            foreach (UnityAction action in actions)
            {
                button.onClick.RemoveListener(action);
            }
        }

        public static int IndexOf<T>(this T[] values, T value)
        {
            return Array.IndexOf(values, value);
        }

        public static string ToMinutesString(this float seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            return $"{(int)time.TotalMinutes}:{time.Seconds:00}";
        }

        public static T Instantiate<T>(this T component, Transform parent, bool isActive)
            where T : Component
        {
            T item = Object.Instantiate(component, parent);
            item.SetActive(isActive);

            return item;
        }

        public static T Instantiate<T>(this T component)
            where T : Component
        {
            return Object.Instantiate(component);
        }

        public static T Instantiate<T>(this T component, Transform parent)
            where T : Object
        {
            return Object.Instantiate(component, parent);
        }

        public static T Instantiate<T>(this T component, bool isActive = true)
            where T : Component
        {
            T @object = Object.Instantiate(component);
            @object.SetActive(isActive);

            return @object;
        }

        public static T Instantiate<T>(this T component, Vector3 position, Quaternion rotation)
            where T : Component
        {
            return Object.Instantiate(component, position, rotation);
        }

        public static T Instantiate<T>(this T component, Vector3 position, Quaternion rotation, Transform parent)
            where T : Component
        {
            return Object.Instantiate(component, position, rotation, parent);
        }

        public static void SetText(this TMP_Text textWindow, int value)
        {
            textWindow.SetText(value.ToString());
        }

        public static int GetStateLayerIndex(this Animator animator, int hash)
        {
            for (int i = 0; i < animator.layerCount; i++)
            {
                if (animator.HasState(i, hash))
                {
                    return i;
                }
            }

            return -1;
        }

        public static bool IsAnimationFinished(this Animator animator, int hash, int layerIndex = 0)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
            bool isCurrentState = stateInfo.shortNameHash == hash;

            return isCurrentState == false && (stateInfo.normalizedTime >= 1 || stateInfo.loop);
        }

        public static void DestroyGameObject(this Component component)
        {
            if (component != null)
            {
                Object.Destroy(component.gameObject);
            }
        }

        public static void DestroyComponent(this Component component)
        {
            if (component != null)
            {
                Object.Destroy(component);
            }
        }

        public static void SetShapeRadius(this ParticleSystem system, float radius)
        {
            ParticleSystem.ShapeModule shapeModule = system.shape;
            shapeModule.radius = radius;
        }

        public static void PlayRandomPitch(this AudioSource audioSource, float minPitch = 0.9f, float maxPitch = 1.1f)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.Play();
        }

        public static void SetPosition(this Component component, Transform transform)
        {
            component.transform.position = transform.position;
        }

        public static void SetPosition(this Component component, Vector3 position)
        {
            component.transform.position = position;
        }

        public static bool Approximately(this float value, float second)
        {
            return Mathf.Approximately(value, second);
        }

        public static int GetIntLength(this float value)
        {
            return value.ApproximatelyOrLess(0f) ? 1 : (int)Mathf.Log10(Mathf.Abs(value)) + 1;
        }

        public static string SmartRound(this float value)
        {
            int index = 0;
            float sign = Mathf.Sign(value);

            value.AbsThis();

            while (value.ApproximatelyOrMore(RoundThreshold) && index < _suffixes.Length - 1)
            {
                index++;
                value /= RoundThreshold;
            }

            value *= sign;
            float roundResult = Mathf.Floor(value * 10f) / 10f;

            string result = roundResult.ToString(FormatF1, CultureInfo.InvariantCulture).Replace(EmptyDecimal, string.Empty);

            return result + _suffixes[index];
        }

        public static string SmartRound(this int value)
        {
            return ((float)value).SmartRound();
        }

        public static void AbsThis(this ref float value)
        {
            value = Mathf.Abs(value);
        }

        public static void AbsThis(this ref int value)
        {
            value = Mathf.Abs(value);
        }

        public static float Clamp(this float value, float min, float max, bool isErrorLogged = false)
        {
            if (value < min)
            {
                Log(isErrorLogged);

                return min;
            }

            if (value > max)
            {
                Log(isErrorLogged);

                return max;
            }

            return value;

            static void Log(bool isErrorLogged)
            {
                if (isErrorLogged)
                {
                    Debug.LogError("Argument Out Of Range");
                }
            }
        }

        public static int Clamp(this int value, int min, int max)
        {
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }

            return value;
        }

        public static int ClampMax(this int value, int max)
        {
            if (value > max)
            {
                value = max;
            }

            return value;
        }

        public static float ClampMax(this float value, float max)
        {
            if (value > max)
            {
                value = max;
            }

            return value;
        }

        public static bool Approximately(this Vector3 vector, Vector3 value)
        {
            return Mathf.Approximately(vector.x, value.x) &&
                Mathf.Approximately(vector.y, value.y) &&
                Mathf.Approximately(vector.z, value.z);
        }

        public static bool ApproximatelyOrLess(this float value, float argument)
        {
            return value < argument || value.Approximately(argument);
        }

        public static bool ApproximatelyOrMore(this float value, float argument)
        {
            return value > argument || value.Approximately(argument);
        }

        public static float DistanceTo(this Vector3 from, Vector3 to)
        {
            return (to - from).magnitude;
        }

        public static Vector3 DirectionTo(this Vector3 from, Vector3 to)
        {
            return (to - from).normalized;
        }

        public static float SqrDistanceTo(this Transform transform, Transform target)
        {
            return (target.position - transform.position).sqrMagnitude;
        }

        public static float SqrDistanceTo(this Transform transform, Vector3 position)
        {
            return (position - transform.position).sqrMagnitude;
        }

        public static float DistanceTo(this Transform transform, Transform target)
        {
            return (target.position - transform.position).magnitude;
        }

        public static float DistanceTo(this Transform transform, Vector3 position)
        {
            return (position - transform.position).magnitude;
        }

        public static void SetText(this TMP_Text text, float value)
        {
            text.text = value.ToString();
        }

        public static float Round(this float value)
        {
            return (float)Math.Round(value);
        }

        public static float Round1(this float value)
        {
            return (float)Math.Round(value * 10f) / 10f;
        }

        public static float Round2(this float value)
        {
            return (float)Math.Round(value * 100f) / 100f;
        }

        public static float Pow(this float value, float power)
        {
            return (float)Math.Pow(value, power);
        }

        public static float Pow(this int value, float power)
        {
            return (float)Math.Pow(value, power);
        }

        public static bool IsEmpty<T>(this ICollection<T> collection)
        {
            if (collection == null)
            {
                return false;
            }

            return collection.Count == 0;
        }

        public static bool IsNotEmpty<T>(this ICollection<T> collection)
        {
            return collection.Count > 0;
        }

        public static T GetClosestTo<T>(this ICollection<T> collection, Transform transform)
            where T : Component
        {
            T closest = null;
            float minDistance = float.MaxValue;

            foreach (T item in collection)
            {
                if (item == null)
                {
                    continue;
                }

                float distance = transform.SqrDistanceTo(item.transform);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = item;
                }
            }

            return closest;
        }

        public static List<T> GetClosestTo<T>(this ICollection<T> collection, Transform transform, int count)
            where T : Component
        {
            if (collection == null || count <= 0)
            {
                return new List<T>();
            }

            List<ItemDistanceData<T>> itemsWithDistance = new(collection.Count);

            foreach (T item in collection)
            {
                if (item != null && item.transform != null)
                {
                    float distance = transform.SqrDistanceTo(item.transform);
                    itemsWithDistance.Add(new ItemDistanceData<T>(item, distance));
                }
            }

            itemsWithDistance.Sort((first, second) => first.Distance.CompareTo(second.Distance));

            int resultCount = Math.Min(count, itemsWithDistance.Count);
            List<T> result = new(resultCount);

            for (int i = 0; i < resultCount; i++)
            {
                result.Add(itemsWithDistance[i].Item);
            }

            return result;
        }

        public static void RemoveInactive<T>(this HashSet<T> collection)
            where T : Component
        {
            collection.RemoveWhere(item => item == null || item.IsActive() == false);
        }

        public static float Sqr(this float value)
        {
            return value * value;
        }

        public static int Sqr(this int value)
        {
            return value * value;
        }

        public static T GetRandom<T>(this T[] array)
        {
            return array.Length switch
            {
                0 => default,
                1 => array[0],
                _ => array[Random.Range(0, array.Length)]
            };
        }

        public static T ElementAtOrLast<T>(this T[] array, int index)
        {
            if (index >= array.Length)
            {
                return array[^1];
            }

            return array[index];
        }

        public static void ScaleTo(this Transform transform, float value)
        {
            transform.localScale = new(value, value, value);
        }

        public static Vector3 Minus(this Vector3 vector, float value)
        {
            vector.x -= value;
            vector.y -= value;
            vector.z -= value;

            return vector;
        }

        public static float ClampMin(this float value, float min)
        {
            if (value < min)
            {
                return min;
            }

            return value;
        }

        public static void ClampThisMin(this ref float value, float min)
        {
            if (value < min)
            {
                value = min;
            }
        }

        public static Dictionary<TKey, float> Merge<TKey>(
            this Dictionary<TKey, float> target,
            Dictionary<TKey, float> source)
            where TKey : struct, Enum
        {
            foreach (KeyValuePair<TKey, float> pair in source)
            {
                TKey key = pair.Key;
                float value = pair.Value;

                if (target.ContainsKey(key))
                {
                    target[key] += value;
                }
                else
                {
                    target[key] = value;
                }
            }

            return target;
        }

        public static void AddIfValueNotNull<TKey, TValue>(
            this Dictionary<TKey, TValue> collection,
            TKey key,
            TValue value)
            where TValue : class
        {
            if (value != null)
            {
                collection[key] = value;
            }
        }

        public static float GetFloat(this AudioMixerGroup mixerGroup, string paramName)
        {
            if (mixerGroup.audioMixer.GetFloat(paramName, out float result) == false)
            {
                Debug.LogWarning($"{paramName} is missing");
            }

            return result;
        }

        public static void SetFloat(this AudioMixerGroup mixerGroup, string paramName, float value)
        {
            if (mixerGroup.audioMixer.SetFloat(paramName, value) == false)
            {
                Debug.LogWarning($"{paramName} is missing");
            }
        }

        public static void Subscribe(this Toggle toggle, UnityAction<bool> action)
        {
            toggle.onValueChanged.AddListener(action);
        }

        public static void Unsubscribe(this Toggle toggle, UnityAction<bool> action)
        {
            toggle.onValueChanged.RemoveListener(action);
        }

        public static void UnsubscribeAll(this Toggle toggle)
        {
            toggle.onValueChanged.RemoveAllListeners();
        }

        public static void Subscribe(this Slider slider, UnityAction<float> action)
        {
            slider.onValueChanged.AddListener(action);
        }

        public static void Unsubscribe(this Slider slider, UnityAction<float> action)
        {
            slider.onValueChanged.RemoveListener(action);
        }

        public static void UnsubscribeAll(this Slider slider)
        {
            slider.onValueChanged.RemoveAllListeners();
        }

        public static bool HasAttribute<T>(this MemberInfo member)
            where T : Attribute
        {
            return Attribute.IsDefined(member, typeof(T));
        }

        private struct ItemDistanceData<T>
            where T : Component
        {
            public T Item;
            public float Distance;

            public ItemDistanceData(T item, float distance)
            {
                Item = item;
                Distance = distance;
            }
        }
    }
}
