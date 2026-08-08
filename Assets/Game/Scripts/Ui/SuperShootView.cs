using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class SuperShootView : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _circleRotationDuration = 4f;
		[SerializeField][Min(0.1f)] private float _colorPulseDuration = 0.6f;
		[SerializeField] private Transform _superShootCircle;
		[SerializeField] private Transform _superShootFrame;
		[SerializeField] private Color _highlightColor = Color.white;

		private IconContainer[] _icons;
		private Color _originalColor;

		private Tween _circleTween;
		private Sequence _iconsTween;

		private void OnDestroy()
		{
			KillTweens();
		}

		public void SetView(IconContainer[] icons)
		{
			_icons = icons.ThrowIfNullOrEmpty();
			_originalColor = _icons[0].Icon.color;
		}

		public void Highlight()
		{
			KillTweens();

			_superShootFrame.Enable();
			_superShootCircle.Enable();

			_superShootCircle.transform.localRotation = Quaternion.identity;

			_circleTween = _superShootCircle.transform
				.DOLocalRotate(new Vector3(0, 0, -360f), _circleRotationDuration, RotateMode.FastBeyond360)
				.SetEase(Ease.Linear)
				.SetLoops(-1, LoopType.Restart);

			_iconsTween = DOTween.Sequence();

			for (int i = 0; i < _icons.Length; i++)
			{
				_iconsTween.Join(_icons[i].Icon.DOColor(_highlightColor, _colorPulseDuration));
			}

			_iconsTween
				.SetEase(Ease.Linear)
				.SetLoops(-1, LoopType.Yoyo);
		}

		public void Unhighlight()
		{
			_superShootFrame.Disable();
			_superShootCircle.Disable();

			KillTweens();
			_icons.ForEach(icon => icon.Icon.color = _originalColor);
		}

		private void KillTweens()
		{
			_circleTween?.Kill();
			_iconsTween?.Kill();
		}
	}
}
