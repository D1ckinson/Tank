using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public static class Utilities
    {
        private const float FullCircleDegrees = 360f;

        public static float RandomAngle => Random.Range(0f, FullCircleDegrees);
        public static Quaternion RandomRotation => Quaternion.Euler(0, RandomAngle, 0);
        public static bool RandomBool => Random.Range(0, 2) == 0;
        public static float Random01 => Random.Range(0f, 1f);

        public static Vector3 GenerateDirection(float positionY = 0)
        {
            float randomAngle = RandomAngle;

            return new(Mathf.Cos(randomAngle), positionY, Mathf.Sin(randomAngle));
        }

        public static Vector3 GenerateOffset(float maxOffset)
        {
            float x = Random.Range(-maxOffset, maxOffset);
            float z = Random.Range(-maxOffset, maxOffset);

            return new(x, 0f, z);
        }
    }
}
