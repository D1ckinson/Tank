using System.Collections;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public abstract class Bullet : MonoBehaviour
	{
		[SerializeField] private LayerMask _bulletLayer;
		[SerializeField] private Transform _model;
		[SerializeField] private ParticleSystem _effect;
		[SerializeField][Min(2f)] private float _lifeTime = 3f;

		private Coroutine _waitEffectRoutine;
		private Coroutine _disableRoutine;

		[field: SerializeField][field: Min(0.1f)] public float FlySpeed { get; private set; } = 5f;
		[field: SerializeField][field: Min(0.1f)] public float Damage { get; private set; } = 10f;
		[field: SerializeField][field: Min(0.1f)] public float DamageRadius { get; private set; } = 5f;

		public LayerMask MaskToHit { get; private set; }

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			Gizmos.DrawWireSphere(transform.position, DamageRadius);
		}
#endif

		private void Awake()
		{
			MaskToHit = ~_bulletLayer;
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
			yield return new WaitForSeconds(_lifeTime);

			this.Disable();
			_model.Enable();
		}
	}
}
