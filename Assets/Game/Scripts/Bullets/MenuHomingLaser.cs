using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	[RequireComponent(typeof(Rigidbody))]
	public class MenuHomingLaser : Bullet
	{
		[SerializeField][Min(0.1f)] private float _rotateSpeed = 3.5f;
		[SerializeField][Min(0.1f)] private float _forwardDistance = 10f;
		[SerializeField][Min(0.1f)] private float _offsetRadius = 3f;

		private Rigidbody _rigidbody;
		private Vector3 _targetPosition;

		public override void Fly(Vector3 _)
		{
			SetupTarget();
		}

		protected override void OnAwake()
		{
			_rigidbody = GetComponent<Rigidbody>();
			_rigidbody.useGravity = false;
		}

		private void FixedUpdate()
		{
			_rigidbody.velocity = transform.forward * FlySpeed;

			Vector3 direction = (_targetPosition - transform.position).normalized;
			Vector3 rotationAmount = Vector3.Cross(transform.forward, direction);

			_rigidbody.angularVelocity = rotationAmount * _rotateSpeed;
		}

		private void SetupTarget()
		{
			Camera camera = Camera.main;

			Vector3 point = camera.transform.position + camera.transform.forward * _forwardDistance;

			Vector2 randomCircle = Random.insideUnitCircle.normalized * _offsetRadius;
			Vector3 offset = (camera.transform.right * randomCircle.x) + (camera.transform.up * randomCircle.y);

			_targetPosition = point + offset;
		}
	}
}
