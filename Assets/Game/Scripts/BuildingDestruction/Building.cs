using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Scripts.BuildingDestruction
{
	public class Building : MonoBehaviour
	{
		[Header("Настройки")]
		[SerializeField] private float _contactThreshold = 0.05f;

		[ContextMenu("Сгенерировать граф здания (ClosestPoint)")]
		public void BakeGraphClosestPoint()
		{
			MeshFilter[] filters = GetComponentsInChildren<MeshFilter>(true);
			List<BuildingNode> nodesToBake = new();

			// 1. Добавляем BuildingNode на все блоки
			foreach (MeshFilter filter in filters)
			{
				if (filter.TryGetComponent<BuildingFoundation>(out _)
					|| filter.TryGetComponent<Renderer>(out _) == false)
				{
					continue;
				}

				if (filter.TryGetComponent(out BuildingNode node) == false)
				{
					node = filter.gameObject.AddComponent<BuildingNode>();
				}

				node.Initialize();
				nodesToBake.Add(node);
			}

			// 2. Добавляем MeshCollider на ВСЕ объекты (включая фундамент) - НЕ УДАЛЯЕМ!
			foreach (MeshFilter filter in filters)
			{
				if (filter.TryGetComponent<Renderer>(out _) == false)
				{
					continue;
				}

				if (filter.TryGetComponent(out MeshCollider existing))
				{
					existing.convex = true;
					existing.isTrigger = false;
				}
				else
				{
					MeshCollider collider = filter.gameObject.AddComponent<MeshCollider>();
					collider.convex = true;
					collider.isTrigger = false;
				}
			}

			// 3. Добавляем Rigidbody (кинематический) на все блоки для физики разрушения
			foreach (MeshFilter filter in filters)
			{
				if (filter.TryGetComponent<Renderer>(out _) == false)
				{
					continue;
				}

				if (filter.TryGetComponent<Rigidbody>(out _) == false)
				{
					Rigidbody rb = filter.gameObject.AddComponent<Rigidbody>();
					rb.isKinematic = true;
					rb.useGravity = false;
				}
			}

			Physics.SyncTransforms();

			// 4. Собираем все коллайдеры для быстрого доступа
			Dictionary<GameObject, Collider> colliderMap = new();

			foreach (MeshFilter filter in filters)
			{
				if (filter.TryGetComponent<Renderer>(out _) == false)
				{
					continue;
				}

				if (filter.TryGetComponent(out Collider col))
				{
					colliderMap[filter.gameObject] = col;
				}
			}

			// 5. Находим фундамент
			Collider foundationCollider = null;

			foreach (MeshFilter filter in filters)
			{
				if (filter.TryGetComponent<BuildingFoundation>(out _)
					&& colliderMap.TryGetValue(filter.gameObject, out foundationCollider))
				{
					Debug.Log($"✅ Найден фундамент: {filter.gameObject.name}");

					break;
				}
			}

			if (foundationCollider == null)
			{
				Debug.LogError("❌ Фундамент не найден или не имеет Collider!");
			}

			// 6. Ищем соседей
			for (int i = 0; i < nodesToBake.Count; i++)
			{
				BuildingNode currentNode = nodesToBake[i];

				if (currentNode == null)
				{
					continue;
				}

				if (colliderMap.TryGetValue(currentNode.gameObject, out Collider currentCollider) == false)
				{
					Debug.LogWarning($"У ноды {currentNode.name} нет Collider!");

					continue;
				}

				// Проверяем фундамент
				if (foundationCollider != null)
				{
					bool isGrounded = AreCollidersTouching(currentCollider, foundationCollider, _contactThreshold);

					if (isGrounded)
					{
						currentNode.SetGrounded(true);
						Debug.Log($"✅ {currentNode.name} заземлен!");
					}
				}

				// Проверяем другие ноды
				for (int j = i + 1; j < nodesToBake.Count; j++)
				{
					BuildingNode otherNode = nodesToBake[j];

					if (otherNode == null)
					{
						continue;
					}

					if (colliderMap.TryGetValue(otherNode.gameObject, out Collider otherCollider) == false)
					{
						continue;
					}

					if (AreCollidersTouching(currentCollider, otherCollider, _contactThreshold))
					{
						currentNode.AddNeighbor(otherNode);
						otherNode.AddNeighbor(currentNode);
					}
				}
			}

			// 7. Проверяем результат
			int groundedCount = 0;

			foreach (BuildingNode node in nodesToBake)
			{
				if (node.IsGrounded)
				{
					groundedCount++;
				}
			}

			Debug.Log($"[Building] Граф построен! Нод: {nodesToBake.Count}, заземлено: {groundedCount}");

			CheckOrphans(nodesToBake);
		}

		private bool AreCollidersTouching(Collider colliderA, Collider colliderB, float threshold)
		{
			if (colliderA == null || colliderB == null)
			{
				return false;
			}

			Vector3 centerB = colliderB.bounds.center;

			Vector3 pointOnA = colliderA.ClosestPoint(centerB);
			Vector3 pointOnB = colliderB.ClosestPoint(pointOnA);

			float distance = Vector3.Distance(pointOnA, pointOnB);

			return distance < threshold;
		}

		private void CheckOrphans(List<BuildingNode> nodes)
		{
			int orphanCount = 0;

			foreach (BuildingNode node in nodes)
			{
				if (node == null || node.IsDestroyed)
				{
					continue;
				}

				if (node.Neighbors.Count == 0 && node.IsGrounded == false)
				{
					Debug.LogWarning($"⚠️ Сирота: {node.name} (нет соседей и не заземлен)");
					orphanCount++;
				}
			}

			if (orphanCount > 0)
			{
				Debug.LogWarning($"Найдено {orphanCount} сирот! Попробуйте увеличить contactThreshold (сейчас {_contactThreshold})");
			}
		}

		[ContextMenu("Очистить все BuildingNode")]
		public void ClearAllNodes()
		{
			BuildingNode[] nodes = GetComponentsInChildren<BuildingNode>(true);

			foreach (BuildingNode node in nodes)
			{
				if (Application.isPlaying)
				{
					Destroy(node);
				}
				else
				{
					DestroyImmediate(node);
				}
			}

			Debug.Log($"Удалено {nodes.Length} компонентов BuildingNode");
		}

		[ContextMenu("Удалить физику (Colliders + Rigidbodies)")]
		public void RemovePhysics()
		{
			MeshFilter[] filters = GetComponentsInChildren<MeshFilter>(true);
			int removedCount = 0;

			foreach (MeshFilter filter in filters)
			{
				if (filter.TryGetComponent<Renderer>(out _) == false)
				{
					continue;
				}

				if (filter.TryGetComponent(out MeshCollider collider))
				{
					if (Application.isPlaying)
					{
						Destroy(collider);
					}
					else
					{
						DestroyImmediate(collider);
					}

					removedCount++;
				}

				if (filter.TryGetComponent(out Rigidbody rb))
				{
					if (Application.isPlaying)
					{
						Destroy(rb);
					}
					else
					{
						DestroyImmediate(rb);
					}

					removedCount++;
				}
			}

			Debug.Log($"Удалено {removedCount} компонентов физики");
		}
	}
}