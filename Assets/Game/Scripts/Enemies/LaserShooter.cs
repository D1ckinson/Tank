using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class LaserShooter : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _maxDistance = 50f;
		[SerializeField][Min(0.1f)] private float _damagePerSecond = 10f;
		[SerializeField] private LayerMask _hitMask;
		[SerializeField] private AudioSource _audio;
		[SerializeField] private LineRenderer _lineRenderer;

		private Transform _target;
		private bool _isShooting;
		private float _damageTimer;

		public void SetTarget(Transform target)
		{
			_target = target;
		}

		public void StartShooting()
		{
			_isShooting = true;
			_lineRenderer.enabled = true;
		}

		public void StopShooting()
		{
			_isShooting = false;
			_lineRenderer.enabled = false;
		}

		private void Update()
		{
			if (_isShooting == false || _target == null)
			{
				return;
			}

			Vector3 direction = (_target.position - transform.position).normalized;
			Ray ray = new(transform.position, direction);

			if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _hitMask) == false)
			{
				_lineRenderer.SetPosition(0, transform.position);
				_lineRenderer.SetPosition(1, transform.position + direction * _maxDistance);
				_audio.Play();

				return;
			}

			_lineRenderer.SetPosition(0, transform.position);
			_lineRenderer.SetPosition(1, hit.point);

			if (hit.collider.TryGetComponent(out IDamageable damageable) == false)
			{
				return;
			}

			_damageTimer += Time.deltaTime;

			if (_damageTimer >= 1f)
			{
				damageable.TakeDamage(_damagePerSecond, transform.position);
				_damageTimer = 0f;
			}
		}
	}
}
