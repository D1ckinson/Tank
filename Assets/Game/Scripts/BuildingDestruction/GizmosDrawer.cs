using UnityEngine;
using System.Collections.Generic;

namespace Assets.Game.Scripts.BuildingDestruction
{
	[ExecuteInEditMode]
	public class GizmosDrawer : MonoBehaviour
	{
		[Header("Визуализация")]
		[SerializeField] private bool _showNeighbors = true;
		[SerializeField] private bool _showDebugPoints = false;
		[SerializeField] private Color _neighborColor = Color.green;
		[SerializeField] private Color _groundedColor = Color.blue;
		[SerializeField] private Color _orphanColor = Color.red;
		[SerializeField] private float _nodeSize = 0.1f;
		[SerializeField] private float _debugPointSize = 0.03f;

		private void OnDrawGizmos()
		{
			if (_showNeighbors == false)
				return;

			BuildingNode[] nodes = GetComponentsInChildren<BuildingNode>(true);

			foreach (BuildingNode node in nodes)
			{
				if (node == null || node.IsDestroyed)
					continue;

				// Получаем центр Bounds
				Vector3 center = GetNodeCenter(node);

				// Цвет
				if (node.IsGrounded)
					Gizmos.color = _groundedColor;
				else if (node.Neighbors.Count == 0)
					Gizmos.color = _orphanColor;
				else
					Gizmos.color = _neighborColor;

				// Рисуем сферу в центре Bounds
				Gizmos.DrawSphere(center, _nodeSize);

				// Рисуем линии к соседям (от центра к центру)
				foreach (BuildingNode neighbor in node.Neighbors)
				{
					if (neighbor == null || neighbor.IsDestroyed)
						continue;

					Vector3 neighborCenter = GetNodeCenter(neighbor);
					Gizmos.DrawLine(center, neighborCenter);
				}
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (_showDebugPoints == false)
				return;

			BuildingNode[] nodes = GetComponentsInChildren<BuildingNode>(true);

			foreach (BuildingNode node in nodes)
			{
				if (node == null || !node.TryGetComponent(out Collider collider))
					continue;

				Vector3 nodeCenter = GetNodeCenter(node);

				// Визуализируем центр Bounds
				Gizmos.color = Color.yellow;
				Gizmos.DrawSphere(nodeCenter, _debugPointSize * 2f);

				// Если есть коллайдер - рисуем его bounds
				Gizmos.color = Color.cyan;
				Gizmos.DrawWireCube(collider.bounds.center, collider.bounds.size);

				// Визуализируем ClosestPoint к другим нодам
				foreach (BuildingNode other in nodes)
				{
					if (other == node || other == null || !other.TryGetComponent(out Collider otherCollider))
						continue;

					Vector3 otherCenter = GetNodeCenter(other);

					Vector3 pointOnThis = collider.ClosestPoint(otherCenter);
					Vector3 pointOnOther = otherCollider.ClosestPoint(pointOnThis);

					float distance = Vector3.Distance(pointOnThis, pointOnOther);

					// Цвет в зависимости от расстояния
					if (distance < 0.05f)
					{
						Gizmos.color = Color.green;
					}
					else
					{
						Gizmos.color = Color.red;
					}
					Gizmos.DrawSphere(pointOnThis, _debugPointSize);

					if (distance < 0.05f)
					{
						Gizmos.color = Color.green;
					}
					else
					{
						Gizmos.color = Color.red;
					}
					Gizmos.DrawSphere(pointOnOther, _debugPointSize);

					// Рисуем линию только если расстояние небольшое
					if (distance < 0.5f)
					{
						Gizmos.color = distance < 0.05f ? Color.green : Color.yellow;
						Gizmos.DrawLine(pointOnThis, pointOnOther);
					}
				}
			}
		}

		private Vector3 GetNodeCenter(BuildingNode node)
		{
			// Пытаемся получить центр через Renderer
			if (node.TryGetComponent(out Renderer renderer))
			{
				return renderer.bounds.center;
			}

			// Пытаемся получить центр через Collider
			if (node.TryGetComponent(out Collider collider))
			{
				return collider.bounds.center;
			}

			// Если ничего нет - используем позицию
			return node.transform.position;
		}
	}
}