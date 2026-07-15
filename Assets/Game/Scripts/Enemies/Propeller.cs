using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Propeller : MonoBehaviour
	{
		[SerializeField] private Vector3 _rotateDirection;
		[SerializeField][Min(0.1f)] float _rotationSpeed = 90f;

		private bool _enabled = true;

		private void Update()
		{
			if (_enabled)
			{
				transform.Rotate(_rotationSpeed * Time.deltaTime * _rotateDirection);
			}
		}

		public void Disable()
		{
			_enabled = false;
		}
	}
}
