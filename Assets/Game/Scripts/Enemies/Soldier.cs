using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Soldier : Enemy
	{
		[SerializeField] private Rigidbody _rigidbody;
		[SerializeField][Min(0f)] private float _deathJumpForce = 5f;
		[SerializeField][Min(0.1f)] private float _destroyDelay = 1f;

		protected override void OnDeath()
		{
			_rigidbody.isKinematic = false;
			_rigidbody.velocity = Vector3.up * _deathJumpForce;

			Destroy(gameObject, _destroyDelay);
		}
	}
}
