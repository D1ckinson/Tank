using System;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class Drone : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _speed = 5f;
		[SerializeField][Min(0.1f)] private float _damage = 50f;
		[SerializeField][Min(0.1f)] private float _damageRadius = 5f;
		[SerializeField][Min(0.1f)] private float _lifeTime = 4f;
		[SerializeField][Min(1)] private int _hitCount = 10;
		[SerializeField] private TransformLeaner _leaner;

		private Vector3 _defaultPosition;
		private Camera _camera;
		private Collider[] _colliders;
		private float _deathTimer;

		public event Action Exploded;

		[field: SerializeField] public Transform CameraPosition { get; private set; }

		public bool IsFlying { get; private set; }

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			Gizmos.DrawWireSphere(transform.position, _damageRadius);
		}
#endif

		private void Awake()
		{
			_colliders = new Collider[_hitCount];
		}

		private void Start()
		{
			_camera = Camera.main;
		}

		private void Update()
		{
			if (IsFlying == false)
			{
				transform.rotation = _camera.transform.rotation;

				return;
			}

			float deltaTime = Time.deltaTime;

			transform.position += _speed * deltaTime * transform.forward;
			transform.rotation = _leaner.GetLeanedRotation(_camera.transform.rotation, deltaTime);

			_deathTimer -= deltaTime;

			if (_deathTimer <= 0f)
			{
				Explode();
			}
		}

		private void OnTriggerEnter(Collider _)
		{
			Explode();
		}

		public void SetDefaultPoint(Vector3 position)
		{
			_defaultPosition = position;
			transform.position = _defaultPosition;
		}

		public void Fly()
		{
			IsFlying = true;
			_deathTimer = _lifeTime;
			_leaner.ResetLean(_camera.transform.eulerAngles.y);
		}

		private void Explode()
		{
			int count = Physics.OverlapSphereNonAlloc(transform.position, _damageRadius, _colliders);

			for (int i = 0; i < count; i++)
			{
				if (_colliders[i].TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(_damage, transform.position);
				}
			}

			IsFlying = false;
			transform.position = _defaultPosition;

			Exploded?.Invoke();
		}
	}
}
