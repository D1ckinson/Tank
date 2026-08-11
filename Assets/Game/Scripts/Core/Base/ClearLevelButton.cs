using Assets.Game.Scripts.Enemies;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Core.Base
{
	public class ClearLevelButton : MonoBehaviour
	{
		[SerializeField] private Button _button;

		private void Awake()
		{
			_button.Subscribe(ClearLevel);
		}

		private void OnDestroy()
		{
			_button.Unsubscribe(ClearLevel);
		}

		private void ClearLevel()
		{
			Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);

			foreach (Enemy enemy in enemies)
			{
				if (enemy == null)
				{
					continue;
				}

				Health health = enemy.GetComponentInChildren<Health>();

				if (health == null)
				{
					continue;
				}

				health.TakeDamage(float.MaxValue, default);
			}
		}
	}
}
