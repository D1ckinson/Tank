using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.BuildingDestruction
{
	public class BuildingNode : MonoBehaviour, IDamageable
	{
		[SerializeField] private List<BuildingNode> _neighbors = new();
		[SerializeField][Min(0.1f)] private float _destroyDelay = 5f;
		[SerializeField] private bool _isGrounded = false;

		public event Action<BuildingNode> OnNodeDestroyed;

		public bool IsDestroyed { get; private set; } = false;
		public bool IsGrounded { get; private set; } = false;
		public IReadOnlyList<BuildingNode> Neighbors => _neighbors;

		private void Start()
		{
			SubscribeToNeighbors();
		}

		private void OnDestroy()
		{
			foreach (BuildingNode neighbor in _neighbors)
			{
				if (neighbor != null)
				{
					neighbor.OnNodeDestroyed -= OnNeighborDestroyed;
				}
			}

			_neighbors.Clear();
		}

		public void Initialize()
		{
			_neighbors.Clear();

			IsDestroyed = false;
			IsGrounded = false;
			_isGrounded = false;
		}

		public void TakeDamage(float _, Vector3 _1)
		{
			DestroyBlock();
		}

		public void AddNeighbor(BuildingNode neighbor)
		{
			if (_neighbors.Contains(neighbor) == false && neighbor != null && neighbor != this)
			{
				_neighbors.Add(neighbor);
			}
		}

		public void SetGrounded(bool grounded)
		{
			_isGrounded = grounded;
		}

		private void DestroyBlock()
		{
			if (IsDestroyed)
			{
				return;
			}

			TriggerCollapse();
		}

		private bool HasPathToGround()
		{
			if (_isGrounded)
			{
				return true;
			}

			if (_neighbors.Count == 0)
			{
				return false;
			}

			Queue<BuildingNode> queue = new();
			HashSet<BuildingNode> visited = new();

			queue.Enqueue(this);
			visited.Add(this);

			while (queue.Count > 0)
			{
				BuildingNode current = queue.Dequeue();

				if (current == null || current.IsDestroyed)
				{
					continue;
				}

				if (current._isGrounded)
				{
					return true;
				}

				foreach (BuildingNode neighbor in current._neighbors)
				{
					if (neighbor != null && neighbor.IsDestroyed == false && visited.Contains(neighbor) == false)
					{
						visited.Add(neighbor);
						queue.Enqueue(neighbor);
					}
				}
			}

			return false;
		}

		private void TriggerCollapse()
		{
			if (IsDestroyed)
			{
				return;
			}

			IsDestroyed = true;

			List<BuildingNode> neighborsCopy = new(_neighbors);

			OnNodeDestroyed?.Invoke(this);

			foreach (BuildingNode neighbor in neighborsCopy)
			{
				if (neighbor != null && !neighbor.IsDestroyed)
				{
					neighbor.OnNodeDestroyed -= OnNeighborDestroyed;
				}
			}

			_neighbors.Clear();
			_isGrounded = false;

			// Уже есть Rigidbody, просто включаем физику
			if (TryGetComponent(out Rigidbody rb))
			{
				rb.isKinematic = false;
				rb.useGravity = true;
			}
			else
			{
				// Если вдруг нет - создаем (но обычно уже есть после BakeGraph)
				rb = gameObject.AddComponent<Rigidbody>();
				rb.isKinematic = false;
				rb.useGravity = true;
			}

			// Отключаем коллайдер чтобы не мешал падению (опционально)
			if (TryGetComponent(out Collider col))
			{
				col.enabled = true; // Оставляем включенным для физики
			}

			transform.SetParent(null);
			Destroy(gameObject, _destroyDelay);
		}

		private void SubscribeToNeighbors()
		{
			if (IsGrounded)
			{
				return;
			}

			foreach (BuildingNode neighbor in _neighbors)
			{
				if (neighbor != null && neighbor != this)
				{
					neighbor.OnNodeDestroyed += OnNeighborDestroyed;
				}
			}

			IsGrounded = true;
		}

		private void OnNeighborDestroyed(BuildingNode destroyedNode)
		{
			if (_neighbors.Remove(destroyedNode))
			{
				destroyedNode.OnNodeDestroyed -= OnNeighborDestroyed;
			}

			if (HasPathToGround() == false)
			{
				TriggerCollapse();
			}
		}
	}
}
