using System.Collections;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public abstract class Bullet : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _lifeTime = 3f;
		[SerializeField][Min(1)] private int _hitCount = 10;
		[SerializeField] private LayerMask _bulletLayer;
		[SerializeField] private Transform _model;
		[SerializeField] private ParticleSystem _effect;

		private Coroutine _waitEffectRoutine;
		private Coroutine _disableRoutine;
		private WaitForSeconds _wait;

		[field: SerializeField][field: Min(0.1f)] public float FlySpeed { get; private set; } = 5f;

		[field: SerializeField][field: Min(0.1f)] public float Damage { get; private set; } = 10f;

		[field: SerializeField][field: Min(0.1f)] public float DamageRadius { get; private set; } = 5f;

		public LayerMask MaskToHit { get; private set; }
		public Collider[] Colliders { get; private set; }

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			Gizmos.DrawWireSphere(transform.position, DamageRadius);
		}
#endif

		private void Awake()
		{
			MaskToHit = ~_bulletLayer;
			Colliders = new Collider[_hitCount];
			_wait = new(_lifeTime);

			OnAwake();
		}

		private void OnEnable()
		{
			if (_disableRoutine != null)
			{
				StopCoroutine(_disableRoutine);
			}

			_disableRoutine = StartCoroutine(DisableRoutine());
		}

		public abstract void Fly(Vector3 to);

		protected void ShowHitEffect()
		{
			_model.Disable();
			_effect.Play();

			if (_waitEffectRoutine != null)
			{
				StopCoroutine(_waitEffectRoutine);
			}

			_waitEffectRoutine = StartCoroutine(WaitEffectEnd());
		}

		protected virtual void OnAwake()
		{
		}

		protected void Explode(bool isEffectShow = true)
		{
			int count = Physics.OverlapSphereNonAlloc(transform.position, DamageRadius, Colliders);

			for (int i = 0; i < count; i++)
			{
				Collider collider = Colliders[i];

				if (collider.TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(Damage, transform.position);
				}
			}

			if (isEffectShow)
			{
				ShowHitEffect();
			}
		}

		private IEnumerator WaitEffectEnd()
		{
			while (_effect.isPlaying)
			{
				yield return null;
			}

			this.Disable();
			_model.Enable();
		}

		private IEnumerator DisableRoutine()
		{
			yield return _wait;

			this.Disable();
			_model.Enable();
		}
	}
}
