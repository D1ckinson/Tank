using Assets.Game.Scripts.Core.Base;
using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MergeItem : MonoBehaviour
	{
		[SerializeField] private TMP_Text _levelText;
		[SerializeField][Range(0.1f, 1f)] private float _modelScale = 0.5f;

		private Transform _model;
		private TankPanel _tankPanel;
		private Tank[] _tanks;

		public void Init(Tank[] tanks, int tankLevel, TankPanel tankPanel)
		{
			_tanks = tanks.ThrowIfNull();
			_tankPanel = tankPanel.ThrowIfNull();
			_levelText.SetText(tankLevel.ThrowIfNegative());

			_model = _tanks[tankLevel % _tanks.Length].Instantiate(transform).transform;
			_model.ScaleTo(_modelScale);
		}
	}
}
