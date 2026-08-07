using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class DamageScreenIndicator : MonoBehaviour
	{
		private const float FullCircleDegree = 360f;

		[SerializeField][Min(0.1f)] private float _fadeDuration = 1.5f;
		[SerializeField] private Ease _fadeEase = Ease.OutQuad;
		[SerializeField] private CanvasGroup[] _indicators;

		private Transform _camera;
		private Tween[] _activeTweens;

		private void Awake()
		{
			_activeTweens = new Tween[_indicators.Length];
		}

		private void Start()
		{
			_camera = Camera.main.transform;
		}

		private void OnDestroy()
		{
			_activeTweens.ForEach(tween => tween?.Kill());
		}

		public void OnDamage(Vector3 direction)
		{
			Vector3 localDirection = _camera.InverseTransformDirection(direction);

			if (localDirection.z < 0)
			{
				localDirection.x = -localDirection.x;
				localDirection.y = -localDirection.y;
			}

			float angle = Mathf.Atan2(localDirection.y, localDirection.x) * Mathf.Rad2Deg;

			if (angle < 0)
			{
				angle += FullCircleDegree;
			}

			float sectorSize = FullCircleDegree / _indicators.Length;

			int sectorIndex = Mathf.FloorToInt(angle / sectorSize);
			sectorIndex = (int)Mathf.Repeat(sectorIndex, _indicators.Length);

			ActivateIndicator(sectorIndex);
		}

		private void ActivateIndicator(int index)
		{
			CanvasGroup targetGroup = _indicators[index];

			_activeTweens[index]?.Kill();

			targetGroup.alpha = 1f;

			_activeTweens[index] = targetGroup.DOFade(0f, _fadeDuration)
				.SetEase(_fadeEase);
		}
	}
}
