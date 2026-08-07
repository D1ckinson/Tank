using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	[RequireComponent(typeof(Rigidbody))]
	public class ArmorPart : MonoBehaviour, IDamageable
	{
		[SerializeField][Min(0.1f)] private float _destroyDelay = 2f;

		private Rigidbody _rigidbody;

		private void Awake()
		{
			_rigidbody = GetComponent<Rigidbody>();
		}

		public void TakeDamage(float _, Vector3 _1)
		{
			_rigidbody.isKinematic = false;
			transform.parent = null;

			Destroy(this, _destroyDelay);
		}
	}
}
