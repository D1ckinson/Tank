using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class ClusterBullet : StraightBullet
	{
		[Header("Cluster Settings")]
		[SerializeField][Min(1)] private int _fragmentCount = 5;
		[SerializeField][Min(0.1f)] private float _spreadRadius = 3f;
		[SerializeField][Min(0.1f)] private float _fragmentForce = 10f;
		[SerializeField] private FragmentBullet _fragmentBullet;

		private Pool<FragmentBullet> _fragmentPool;

		private void OnDestroy()
		{
			_fragmentPool?.Dispose();
		}

		protected override void OnHit(RaycastHit hit)
		{
			DealDamage();
			SpawnFragments(hit.point);
		}

		protected override void OnAwake()
		{
			_fragmentPool = new(_fragmentBullet.Instantiate);
		}

		private void DealDamage()
		{
			Collider[] colliders = Physics.OverlapSphere(transform.position, DamageRadius);

			foreach (Collider collider in colliders)
			{
				if (collider.TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(Damage, transform.position);
				}
			}
		}

		private void SpawnFragments(Vector3 hitPoint)
		{
			for (int i = 0; i < _fragmentCount; i++)
			{
				Vector2 randomOffset = Random.insideUnitCircle * _spreadRadius;

				Vector3 spawnPosition = new(
					hitPoint.x + randomOffset.x,
					hitPoint.y + 0.5f,
					hitPoint.z + randomOffset.y);

				Vector3 forceDirection = new Vector3(
					Random.Range(-1f, 1f),
					1f,
					Random.Range(-1f, 1f)).normalized * _fragmentForce;

				FragmentBullet fragment = _fragmentPool.Get(spawnPosition);
				fragment.Fly(forceDirection);
			}
		}
	}
}
