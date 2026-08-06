using System;
using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.JuicyAnimation
{
	public class JuicyAnimator
	{
		private readonly IJuicyAnimatorData _data;

		private Tween _viewTween;

		public JuicyAnimator(IJuicyAnimatorData data)
		{
			_data = data.ThrowIfNull();
		}

		public void Play(Transform target, JuicyType type = JuicyType.Default, Action onComplete = null)
		{
			target.ThrowIfNull();
			type.ThrowIfDefault();

			JuicySettings settings = _data.Settings[type];
			target.localScale = Vector3.one;

			_viewTween?.Kill();
			_viewTween = DOTween.Sequence()
				.Append(target.DOScale(settings.SquashScale, settings.StepDuration).SetEase(Ease.OutQuad))
				.Append(target.DOScale(settings.StretchScale, settings.StepDuration).SetEase(Ease.InOutQuad))
				.Append(target.DOScale(Vector3.one, settings.StepDuration).SetEase(Ease.InQuad))
				.OnComplete(() => onComplete?.Invoke());
		}

		public void Drop(Transform target, float height = 6f, float duration = 0.7f, Action onComplete = null)
		{
			target.ThrowIfNull();

			Vector3 startPosition = target.position;
			target.position += new Vector3(0, height, 0);

			_viewTween?.Kill();
			_viewTween = target
				.DOMoveY(startPosition.y, duration)
				.SetEase(Ease.InOutFlash)
				.OnComplete(() => onComplete?.Invoke());
		}

		public void Cleanup()
		{
			_viewTween?.Kill();
		}
	}
}
