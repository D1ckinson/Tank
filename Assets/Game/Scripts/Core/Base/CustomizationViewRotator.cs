using Assets.Game.Scripts.Ui;
using AYellowpaper.SerializedCollections;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class CustomizationViewRotator : MonoBehaviour
	{
		[SerializeField][Min(0.01f)] private float _rotationDuration = 0.5f;
		[SerializeField] private Ease _easeType = Ease.OutCubic;

		[SerializeField] private SerializedDictionary<CustomizationTab, float> _rotations;

		private Tween _rotateTween;

		private void OnDestroy()
		{
			_rotateTween?.Kill();
		}

		public void Rotate(CustomizationTab tab)
		{
			if (_rotations.TryGetValue(tab, out float targetAngle) == false)
			{
				Debug.LogWarning($"[CustomizationViewRotator] Rotation for tab '{tab}' is not configured in the dictionary!");

				return;
			}

			Vector3 targetRotation = new(transform.eulerAngles.x, targetAngle, transform.eulerAngles.z);

			_rotateTween?.Kill();
			_rotateTween = transform.DOLocalRotate(targetRotation, _rotationDuration)
				.SetOptions(true)
				.SetEase(_easeType);
		}
	}
}
