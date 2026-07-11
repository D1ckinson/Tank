using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class Bar : MonoBehaviour
	{
		[Header("Controlled Elements")]
		[SerializeField] private Image _indicator;
		[SerializeField] private Image _filling;

		[Header("Settings")]
		[SerializeField][Min(0.1f)] private float _indicatorFillDuration = 1f;
		[SerializeField][Min(0.1f)] private float _enableTime = 0.5f;
		[SerializeField] private bool _isLookingAtCamera = true;

		private Camera _camera;
		private Tween _fillTween;

		private void Awake()
		{
			this.Disable();

			_filling.fillAmount = 1f;
			_indicator.fillAmount = _filling.fillAmount;
		}

		private void Start()
		{
			_camera = Camera.main;
		}

		private void LateUpdate()
		{
			if (_isLookingAtCamera == false || _camera == null)
			{
				return;
			}

			Vector3 lookPoint = new(transform.position.x, _camera.transform.position.y, _camera.transform.position.z);
			transform.LookAt(lookPoint);
		}

		private void OnDestroy()
		{
			_fillTween?.Kill();
		}

		public void FillBar(float current, float max)
		{
			current.ThrowIfNegative();
			max.ThrowIfNegative();

			if (current <= 0f)
			{
				this.Disable();

				return;
			}

			this.Enable();

			float fillPercent = current / max;
			_filling.fillAmount = fillPercent;

			_fillTween?.Kill();
			_fillTween = DOTween.Sequence()
				.Append(_indicator.DOFillAmount(fillPercent, _indicatorFillDuration))
				.AppendInterval(_enableTime)
				.OnComplete(this.Disable);
		}
	}
}
