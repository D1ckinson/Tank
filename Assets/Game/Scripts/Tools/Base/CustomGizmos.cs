using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public sealed class CustomGizmos
    {
        private const int CircleSegmentsCount = 32;
        private const int ConeSegmentsCount = 20;
        private const int FullCircleDegrees = 360;
        private const float Half = 0.5f;

        private static readonly Color _baseColor = Color.yellow;

        public static void DrawCircle(Vector3 center, float radius, Color? color = null)
        {
            radius.ThrowIfZeroOrLess();

            Gizmos.color = color ?? _baseColor;
            float angleStep = FullCircleDegrees / CircleSegmentsCount;

            Vector3 startPoint = CalculatePoint(0);

            for (int i = 1; i <= CircleSegmentsCount + 1; i++)
            {
                float angle = i * angleStep * Mathf.Deg2Rad;
                Vector3 endPoint = CalculatePoint(angle);

                Gizmos.DrawLine(startPoint, endPoint);
                startPoint = endPoint;
            }

            Vector3 CalculatePoint(float angle)
            {
                Vector3 point = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;

                return point;
            }
        }

        public static void DrawCone(Vector3 center, Vector3 direction, float radius, float angle, Color? color = null)
        {
            direction.ThrowIfNotNormalize();
            radius.ThrowIfZeroOrLess();
            angle.ThrowIfZeroOrLess();

            Gizmos.color = color ?? _baseColor;

            float halfAngle = angle * Half;

            Vector3 rightDirection = Quaternion.Euler(0, halfAngle, 0) * direction;
            Vector3 leftDirection = Quaternion.Euler(0, -halfAngle, 0) * direction;

            Gizmos.DrawLine(center, center + rightDirection * radius);
            Gizmos.DrawLine(center, center + leftDirection * radius);

            float angleStep = angle / ConeSegmentsCount;
            Vector3 previousPoint = center + leftDirection * radius;

            for (int i = 1; i <= ConeSegmentsCount; i++)
            {
                float currentAngle = -halfAngle + angleStep * i;
                Vector3 nextPoint = center + Quaternion.Euler(0, currentAngle, 0) * direction * radius;

                Gizmos.DrawLine(previousPoint, nextPoint);

                previousPoint = nextPoint;
            }
        }
    }
}
