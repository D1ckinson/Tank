using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Game.Scripts.BuildingDestruction
{
	public class Building : MonoBehaviour
	{
		[SerializeField] private float _contactThreshold = 0.05f;

		[ContextMenu("Сгенерировать граф здания (ClosestPoint)")]
		public void BakeGraphClosestPoint()
		{
			MeshFilter[] filters = GetComponentsInChildren<MeshFilter>(true);
			List<BuildingNode> nodesToBake = new();
			Dictionary<GameObject, Collider> colliderMap = new();
			Collider foundationCollider = null;

			foreach (MeshFilter filter in filters)
			{
				if (filter.TryGetComponent<Renderer>(out _) == false)
				{
					continue;
				}

				if (filter.TryGetComponent(out MeshCollider meshCollider) == false)
				{
					meshCollider = filter.gameObject.AddComponent<MeshCollider>();
				}

				meshCollider.convex = true;
				meshCollider.isTrigger = false;
				colliderMap[filter.gameObject] = meshCollider;

				if (filter.TryGetComponent(out Rigidbody rigidbody) == false)
				{
					rigidbody = filter.gameObject.AddComponent<Rigidbody>();
				}

				rigidbody.isKinematic = true;
				rigidbody.useGravity = false;

				if (filter.TryGetComponent<BuildingFoundation>(out _))
				{
					foundationCollider = meshCollider;
					Debug.Log($"✅ Найден фундамент: {filter.gameObject.name}");
				}
				else
				{
					if (filter.TryGetComponent(out BuildingNode node) == false)
					{
						node = filter.gameObject.AddComponent<BuildingNode>();
					}

					node.Initialize();
					nodesToBake.Add(node);
				}
			}

			Physics.SyncTransforms();

			if (foundationCollider == null)
			{
				Debug.LogError("❌ Фундамент не найден или не имеет Collider!");
			}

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

				if (foundationCollider != null)
				{
					bool isGrounded = AreCollidersTouching(currentCollider, foundationCollider, _contactThreshold);

					if (isGrounded)
					{
						currentNode.SetGrounded(true);
						Debug.Log($"✅ {currentNode.name} заземлен!");
					}
				}

				for (int j = i + 1; j < nodesToBake.Count; j++)
				{
					BuildingNode otherNode = nodesToBake[j];

					if (otherNode == null
						|| colliderMap.TryGetValue(otherNode.gameObject, out Collider neighborCollider) == false)
					{
						continue;
					}

					if (AreCollidersTouching(currentCollider, neighborCollider, _contactThreshold))
					{
						currentNode.AddNeighbor(otherNode);
						otherNode.AddNeighbor(currentNode);
					}
				}
			}

			int groundedCount = nodesToBake.Count(node => node != null && node.IsGrounded);
			Debug.Log($"[Building] Граф построен! Нод: {nodesToBake.Count}, заземлено: {groundedCount}");

			CheckOrphans(nodesToBake);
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

				if (filter.TryGetComponent(out Rigidbody rigidbody))
				{
					if (Application.isPlaying)
					{
						Destroy(rigidbody);
					}
					else
					{
						DestroyImmediate(rigidbody);
					}

					removedCount++;
				}
			}

			Debug.Log($"Удалено {removedCount} компонентов физики");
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
	}
}
