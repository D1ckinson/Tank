using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Assets.Scripts.Tools.Base
{
    public static class Constants
    {
        public const int CompareAccuracy = 10;
        public const float Epsilon = 0.0001f;
        public const float FullCircleDegrees = 360f;
        public const float SecondsInMinute = 60f;
        public const string LeaderboardName = "TimeLeaderboard";
        public const char PercentChar = '%';

        public static float PercentToMultiplier(float value, float from = 100)
        {
            if (value < 0 || from < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            return value / from;
        }

        public static float PercentToMultiplier(int value, float from = 100)
        {
            if (value < 0 || from < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            return value / from;
        }

        public static IEnumerable<T> GetEnums<T>()
            where T : Enum
        {
            return (IEnumerable<T>)Enum.GetValues(typeof(T));
        }

        public static Type[] GetSubclasses<T>()
        {
            return Assembly.GetAssembly(typeof(T))
                .GetTypes()
                .Where(Predicate).ToArray();

            static bool Predicate(Type type)
            {
                return type.IsAbstract == false && type.IsSubclassOf(typeof(T));
            }
        }

        public static Type[] GetSubclasses(Type type)
        {
            return Assembly.GetAssembly(type)
                .GetTypes()
                .Where(Predicate).ToArray();

            static bool Predicate(Type type)
            {
                return type.IsAbstract == false && type.IsSubclassOf(type);
            }
        }
    }
}
